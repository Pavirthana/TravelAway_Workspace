using System;
using System.Linq;
using System.Threading;
using System.Threading.Tasks;
using TravelAway.API.DTOs;
using TravelAway.API.Models;
using TravelAway.API.Repositories;

namespace TravelAway.API.Services
{
    /// <summary>
    /// Handles public review listing/aggregation and authenticated review submission,
    /// recalculating and persisting the target item's average rating server-side.
    /// </summary>
    public sealed class ReviewService : IReviewService
    {
        private readonly IReviewRepository _reviewRepository;
        private readonly ICustomerRepository _customerRepository;
        private readonly IPackageRepository _packageRepository;
        private readonly IHotelRepository _hotelRepository;
        private readonly IVehicleRepository _vehicleRepository;

        public ReviewService(
            IReviewRepository reviewRepository,
            ICustomerRepository customerRepository,
            IPackageRepository packageRepository,
            IHotelRepository hotelRepository,
            IVehicleRepository vehicleRepository)
        {
            _reviewRepository = reviewRepository;
            _customerRepository = customerRepository;
            _packageRepository = packageRepository;
            _hotelRepository = hotelRepository;
            _vehicleRepository = vehicleRepository;
        }

        public async Task<ServiceResult<ReviewSummaryDto>> GetItemReviewsAsync(
            string itemType,
            int itemId,
            CancellationToken cancellationToken = default)
        {
            var normalizedType = NormalizeItemType(itemType);
            if (normalizedType == null)
            {
                return ServiceResult<ReviewSummaryDto>.BadRequest("ItemType must be one of: Hotel, Package, Vehicle.");
            }

            if (itemId <= 0)
            {
                return ServiceResult<ReviewSummaryDto>.BadRequest("ItemId must be a positive integer.");
            }

            var itemExists = await ItemExistsAsync(normalizedType, itemId, cancellationToken);
            if (!itemExists)
            {
                return ServiceResult<ReviewSummaryDto>.NotFound($"{normalizedType} with ID {itemId} was not found.");
            }

            var reviews = await _reviewRepository.GetByItemAsync(normalizedType, itemId, cancellationToken);
            var count = reviews.Count;
            var average = count > 0
                ? Math.Round((decimal)reviews.Average(r => r.Rating), 2, MidpointRounding.AwayFromZero)
                : 0m;

            return ServiceResult<ReviewSummaryDto>.Ok(new ReviewSummaryDto
            {
                ItemType = normalizedType,
                ItemId = itemId,
                AverageRating = average,
                ReviewCount = count,
                Reviews = reviews.Select(MapReview).ToList()
            });
        }

        public async Task<ServiceResult<ReviewDto>> CreateReviewAsync(
            int customerId,
            CreateReviewDto dto,
            CancellationToken cancellationToken = default)
        {
            if (dto == null)
            {
                return ServiceResult<ReviewDto>.BadRequest("Review payload is required.");
            }

            if (customerId <= 0)
            {
                return ServiceResult<ReviewDto>.Unauthorized("Valid customer identity is required to submit a review.");
            }

            var normalizedType = NormalizeItemType(dto.ItemType);
            if (normalizedType == null)
            {
                return ServiceResult<ReviewDto>.BadRequest("ItemType must be one of: Hotel, Package, Vehicle.");
            }

            if (dto.ItemId <= 0)
            {
                return ServiceResult<ReviewDto>.BadRequest("ItemId must be a positive integer.");
            }

            if (dto.Rating < 1 || dto.Rating > 5)
            {
                return ServiceResult<ReviewDto>.BadRequest("Rating must be between 1 and 5.");
            }

            var trimmedComment = (dto.Comment ?? string.Empty).Trim();
            if (trimmedComment.Length < 3)
            {
                return ServiceResult<ReviewDto>.BadRequest("Review comment must be at least 3 characters.");
            }

            var customer = await _customerRepository.GetByIdAsync(customerId, cancellationToken);
            if (customer == null || !customer.IsActive)
            {
                return ServiceResult<ReviewDto>.NotFound($"Active customer with ID {customerId} was not found.");
            }

            if (!await ItemExistsAsync(normalizedType, dto.ItemId, cancellationToken))
            {
                return ServiceResult<ReviewDto>.NotFound($"{normalizedType} with ID {dto.ItemId} was not found.");
            }

            var review = new Review
            {
                CustomerId = customerId,
                ItemType = normalizedType,
                ItemId = dto.ItemId,
                Rating = dto.Rating,
                Comment = trimmedComment,
                CreatedAt = DateTime.UtcNow
            };

            await _reviewRepository.AddAsync(review, cancellationToken);
            await _reviewRepository.SaveChangesAsync(cancellationToken);

            // Recompute average rating server-side and update the catalog item
            await RecalculateAndUpdateItemRatingAsync(normalizedType, dto.ItemId, cancellationToken);

            review.Customer = customer;
            return ServiceResult<ReviewDto>.Created(MapReview(review));
        }

        private async Task<bool> ItemExistsAsync(string normalizedType, int itemId, CancellationToken cancellationToken) =>
            normalizedType switch
            {
                "Package" => await _packageRepository.GetByIdAsync(itemId, cancellationToken) != null,
                "Hotel" => await _hotelRepository.GetByIdAsync(itemId, cancellationToken) != null,
                "Vehicle" => await _vehicleRepository.GetByIdAsync(itemId, cancellationToken) != null,
                _ => false
            };

        private async Task RecalculateAndUpdateItemRatingAsync(
            string normalizedType,
            int itemId,
            CancellationToken cancellationToken)
        {
            var allReviews = await _reviewRepository.GetByItemAsync(normalizedType, itemId, cancellationToken);
            if (allReviews.Count == 0)
            {
                return;
            }

            var averageDecimal = Math.Round((decimal)allReviews.Average(r => r.Rating), 2, MidpointRounding.AwayFromZero);

            switch (normalizedType)
            {
                case "Package":
                    var package = await _packageRepository.GetByIdAsync(itemId, cancellationToken);
                    if (package != null)
                    {
                        package.Rating = Math.Clamp(averageDecimal, 0m, 5m);
                        _packageRepository.Update(package);
                        await _packageRepository.SaveChangesAsync(cancellationToken);
                    }
                    break;

                case "Hotel":
                    var hotel = await _hotelRepository.GetByIdAsync(itemId, cancellationToken);
                    if (hotel != null)
                    {
                        hotel.Rating = Math.Clamp((int)Math.Round(averageDecimal, MidpointRounding.AwayFromZero), 1, 5);
                        _hotelRepository.Update(hotel);
                        await _hotelRepository.SaveChangesAsync(cancellationToken);
                    }
                    break;

                case "Vehicle":
                    var vehicle = await _vehicleRepository.GetByIdAsync(itemId, cancellationToken);
                    if (vehicle != null)
                    {
                        vehicle.Rating = Math.Clamp(averageDecimal, 0m, 5m);
                        _vehicleRepository.Update(vehicle);
                        await _vehicleRepository.SaveChangesAsync(cancellationToken);
                    }
                    break;
            }
        }

        public static string? NormalizeItemType(string? rawType) =>
            rawType?.Trim().ToLowerInvariant() switch
            {
                "hotel" => "Hotel",
                "package" => "Package",
                "vehicle" => "Vehicle",
                _ => null
            };

        private static ReviewDto MapReview(Review review) => new()
        {
            Id = review.Id,
            CustomerId = review.CustomerId,
            CustomerName = review.Customer?.FullName ?? $"Traveler #{review.CustomerId}",
            ItemType = review.ItemType,
            ItemId = review.ItemId,
            Rating = review.Rating,
            Comment = review.Comment,
            CreatedAt = review.CreatedAt
        };
    }
}
