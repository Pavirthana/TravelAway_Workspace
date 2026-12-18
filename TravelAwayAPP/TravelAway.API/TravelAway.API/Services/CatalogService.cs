using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading;
using System.Threading.Tasks;
using TravelAway.API.DTOs;
using TravelAway.API.Repositories;

namespace TravelAway.API.Services
{
    /// <summary>
    /// Validates catalog query bounds and maps repository entities to DTOs across Catalog, Customer, and Admin controllers.
    /// </summary>
    public sealed class CatalogService : ICatalogService
    {
        private readonly IPackageRepository _packageRepository;
        private readonly IHotelRepository _hotelRepository;
        private readonly IVehicleRepository _vehicleRepository;

        public CatalogService(
            IPackageRepository packageRepository,
            IHotelRepository hotelRepository,
            IVehicleRepository vehicleRepository)
        {
            _packageRepository = packageRepository;
            _hotelRepository = hotelRepository;
            _vehicleRepository = vehicleRepository;
        }

        public async Task<ServiceResult<PagedResultDto<PackageDto>>> SearchPackagesAsync(
            PackageFilterDto filter,
            CancellationToken cancellationToken = default)
        {
            if (filter.MinPrice < 0 || filter.MaxPrice < 0)
            {
                return ServiceResult<PagedResultDto<PackageDto>>.BadRequest("Price filters cannot be negative.");
            }

            if (filter.MinPrice.HasValue && filter.MaxPrice.HasValue && filter.MinPrice > filter.MaxPrice)
            {
                return ServiceResult<PagedResultDto<PackageDto>>.BadRequest("MinPrice cannot be greater than MaxPrice.");
            }

            if (filter.MinDays <= 0 || filter.MaxDays <= 0)
            {
                return ServiceResult<PagedResultDto<PackageDto>>.BadRequest("Duration day filters must be positive.");
            }

            if (filter.MinDays.HasValue && filter.MaxDays.HasValue && filter.MinDays > filter.MaxDays)
            {
                return ServiceResult<PagedResultDto<PackageDto>>.BadRequest("MinDays cannot be greater than MaxDays.");
            }

            if (filter.Guests <= 0)
            {
                return ServiceResult<PagedResultDto<PackageDto>>.BadRequest("Guests filter must be at least 1.");
            }

            if (filter.MinRating < 0 || filter.MinRating > 5)
            {
                return ServiceResult<PagedResultDto<PackageDto>>.BadRequest("MinRating must be between 0 and 5.");
            }

            if (filter.TravelStartDate.HasValue && filter.TravelEndDate.HasValue && filter.TravelEndDate <= filter.TravelStartDate)
            {
                return ServiceResult<PagedResultDto<PackageDto>>.BadRequest("TravelEndDate must be after TravelStartDate.");
            }

            var paged = await _packageRepository.SearchAsync(filter, cancellationToken);
            return ServiceResult<PagedResultDto<PackageDto>>.Ok(new PagedResultDto<PackageDto>
            {
                Items = paged.Items.Select(DtoMapper.ToDto).ToList(),
                TotalCount = paged.TotalCount,
                Page = paged.Page,
                PageSize = paged.PageSize
            });
        }

        public async Task<IReadOnlyList<PackageDto>> GetFeaturedPackagesAsync(
            CancellationToken cancellationToken = default)
        {
            var featured = await _packageRepository.GetFeaturedAsync(cancellationToken);
            return featured.Select(DtoMapper.ToDto).ToList();
        }

        public async Task<ServiceResult<PackageDto>> GetPackageByIdAsync(
            int id,
            CancellationToken cancellationToken = default)
        {
            if (id <= 0)
            {
                return ServiceResult<PackageDto>.BadRequest("Package ID must be a positive integer.");
            }

            var package = await _packageRepository.GetByIdAsync(id, cancellationToken);
            if (package == null)
            {
                return ServiceResult<PackageDto>.NotFound($"Package with ID {id} was not found.");
            }

            return ServiceResult<PackageDto>.Ok(DtoMapper.ToDto(package));
        }

        public async Task<ServiceResult<IReadOnlyList<PackageDto>>> GetPackagesByTypeLegacyAsync(
            string? packageType = null,
            string? searchTerm = null,
            decimal? minPrice = null,
            decimal? maxPrice = null,
            int? guests = null,
            string? sortBy = null,
            bool sortDescending = false,
            CancellationToken cancellationToken = default)
        {
            if (minPrice.HasValue && maxPrice.HasValue && minPrice > maxPrice)
            {
                return ServiceResult<IReadOnlyList<PackageDto>>.BadRequest("minPrice cannot be greater than maxPrice.");
            }

            var normalizedType = string.IsNullOrWhiteSpace(packageType) ||
                                 string.Equals(packageType.Trim(), "null", StringComparison.OrdinalIgnoreCase)
                ? null
                : packageType.Trim();

            var filter = new PackageFilterDto
            {
                PackageType = normalizedType,
                SearchTerm = searchTerm,
                MinPrice = minPrice,
                MaxPrice = maxPrice,
                Guests = guests,
                SortBy = sortBy,
                SortDescending = sortDescending,
                ActiveOnly = true,
                Page = 1,
                PageSize = 100
            };

            var result = await _packageRepository.SearchAsync(filter, cancellationToken);
            return ServiceResult<IReadOnlyList<PackageDto>>.Ok(result.Items.Select(DtoMapper.ToDto).ToList());
        }

        public async Task<ServiceResult<PagedResultDto<HotelDto>>> SearchHotelsAsync(
            HotelFilterDto filter,
            CancellationToken cancellationToken = default)
        {
            if (filter.MinPrice < 0 || filter.MaxPrice < 0)
            {
                return ServiceResult<PagedResultDto<HotelDto>>.BadRequest("Price filters cannot be negative.");
            }

            if (filter.MinPrice.HasValue && filter.MaxPrice.HasValue && filter.MinPrice > filter.MaxPrice)
            {
                return ServiceResult<PagedResultDto<HotelDto>>.BadRequest("MinPrice cannot be greater than MaxPrice.");
            }

            if (filter.Guests <= 0 || filter.Rooms <= 0)
            {
                return ServiceResult<PagedResultDto<HotelDto>>.BadRequest("Guests and Rooms filters must be at least 1.");
            }

            if (filter.MinRating < 1 || filter.MinRating > 5)
            {
                return ServiceResult<PagedResultDto<HotelDto>>.BadRequest("MinRating must be between 1 and 5.");
            }

            if (filter.CheckInDate.HasValue && filter.CheckOutDate.HasValue && filter.CheckOutDate <= filter.CheckInDate)
            {
                return ServiceResult<PagedResultDto<HotelDto>>.BadRequest("CheckOutDate must be after CheckInDate.");
            }

            var paged = await _hotelRepository.SearchAsync(filter, cancellationToken);
            return ServiceResult<PagedResultDto<HotelDto>>.Ok(new PagedResultDto<HotelDto>
            {
                Items = paged.Items.Select(DtoMapper.ToDto).ToList(),
                TotalCount = paged.TotalCount,
                Page = paged.Page,
                PageSize = paged.PageSize
            });
        }

        public async Task<IReadOnlyList<HotelDto>> GetAllHotelsLegacyAsync(
            string? city = null,
            string? searchTerm = null,
            int? minRating = null,
            decimal? maxPrice = null,
            string? sortBy = null,
            bool sortDescending = false,
            CancellationToken cancellationToken = default)
        {
            var paged = await _hotelRepository.SearchAsync(new HotelFilterDto
            {
                City = city,
                SearchTerm = searchTerm,
                MinRating = minRating,
                MaxPrice = maxPrice,
                OnlyAvailable = null,
                SortBy = sortBy,
                SortDescending = sortDescending,
                Page = 1,
                PageSize = 100
            }, cancellationToken);

            return paged.Items.Select(DtoMapper.ToDto).ToList();
        }

        public async Task<ServiceResult<HotelDto>> GetHotelByIdAsync(
            int id,
            CancellationToken cancellationToken = default)
        {
            if (id <= 0)
            {
                return ServiceResult<HotelDto>.BadRequest("Hotel ID must be a positive integer.");
            }

            var hotel = await _hotelRepository.GetByIdAsync(id, cancellationToken);
            if (hotel == null)
            {
                return ServiceResult<HotelDto>.NotFound($"Hotel with ID {id} was not found.");
            }

            return ServiceResult<HotelDto>.Ok(DtoMapper.ToDto(hotel));
        }

        public async Task<ServiceResult<PagedResultDto<VehicleDto>>> SearchVehiclesAsync(
            VehicleFilterDto filter,
            CancellationToken cancellationToken = default)
        {
            var effectiveMaxPrice = filter.MaxPrice ?? filter.MaxPricePerDay;
            if (filter.MinPrice < 0 || effectiveMaxPrice < 0)
            {
                return ServiceResult<PagedResultDto<VehicleDto>>.BadRequest("Price filters cannot be negative.");
            }

            if (filter.MinPrice.HasValue && effectiveMaxPrice.HasValue && filter.MinPrice > effectiveMaxPrice)
            {
                return ServiceResult<PagedResultDto<VehicleDto>>.BadRequest("MinPrice cannot be greater than MaxPrice.");
            }

            if (filter.MinSeats <= 0)
            {
                return ServiceResult<PagedResultDto<VehicleDto>>.BadRequest("MinSeats filter must be at least 1.");
            }

            if (filter.MinRating < 0 || filter.MinRating > 5)
            {
                return ServiceResult<PagedResultDto<VehicleDto>>.BadRequest("MinRating must be between 0 and 5.");
            }

            if (filter.PickupDate.HasValue && filter.ReturnDate.HasValue && filter.ReturnDate <= filter.PickupDate)
            {
                return ServiceResult<PagedResultDto<VehicleDto>>.BadRequest("ReturnDate must be after PickupDate.");
            }

            var paged = await _vehicleRepository.SearchAsync(filter, cancellationToken);
            return ServiceResult<PagedResultDto<VehicleDto>>.Ok(new PagedResultDto<VehicleDto>
            {
                Items = paged.Items.Select(DtoMapper.ToDto).ToList(),
                TotalCount = paged.TotalCount,
                Page = paged.Page,
                PageSize = paged.PageSize
            });
        }

        public async Task<IReadOnlyList<VehicleDto>> GetAllVehiclesLegacyAsync(
            string? vehicleType = null,
            string? city = null,
            string? searchTerm = null,
            int? minSeats = null,
            bool? onlyAvailable = null,
            string? sortBy = null,
            bool sortDescending = false,
            CancellationToken cancellationToken = default)
        {
            var paged = await _vehicleRepository.SearchAsync(new VehicleFilterDto
            {
                VehicleType = vehicleType,
                City = city,
                SearchTerm = searchTerm,
                MinSeats = minSeats,
                OnlyAvailable = onlyAvailable,
                SortBy = sortBy,
                SortDescending = sortDescending,
                Page = 1,
                PageSize = 100
            }, cancellationToken);

            return paged.Items.Select(DtoMapper.ToDto).ToList();
        }

        public async Task<ServiceResult<VehicleDto>> GetVehicleByIdAsync(
            int id,
            CancellationToken cancellationToken = default)
        {
            if (id <= 0)
            {
                return ServiceResult<VehicleDto>.BadRequest("Vehicle ID must be a positive integer.");
            }

            var vehicle = await _vehicleRepository.GetByIdAsync(id, cancellationToken);
            if (vehicle == null)
            {
                return ServiceResult<VehicleDto>.NotFound($"Vehicle with ID {id} was not found.");
            }

            return ServiceResult<VehicleDto>.Ok(DtoMapper.ToDto(vehicle));
        }

        public async Task<ServiceResult<PagedResultDto<UnifiedCatalogItemDto>>> SearchUnifiedCatalogAsync(
            UnifiedCatalogSearchFilterDto filter,
            CancellationToken cancellationToken = default)
        {
            if (filter.MinPrice < 0 || filter.MaxPrice < 0)
            {
                return ServiceResult<PagedResultDto<UnifiedCatalogItemDto>>.BadRequest("Price filters cannot be negative.");
            }

            if (filter.MinPrice.HasValue && filter.MaxPrice.HasValue && filter.MinPrice > filter.MaxPrice)
            {
                return ServiceResult<PagedResultDto<UnifiedCatalogItemDto>>.BadRequest("MinPrice cannot be greater than MaxPrice.");
            }

            if (filter.Guests <= 0 || filter.Rooms <= 0)
            {
                return ServiceResult<PagedResultDto<UnifiedCatalogItemDto>>.BadRequest("Guests and Rooms filters must be at least 1.");
            }

            if (filter.MinRating < 0 || filter.MinRating > 5)
            {
                return ServiceResult<PagedResultDto<UnifiedCatalogItemDto>>.BadRequest("MinRating must be between 0 and 5.");
            }

            if (filter.StartDate.HasValue && filter.EndDate.HasValue && filter.EndDate <= filter.StartDate)
            {
                return ServiceResult<PagedResultDto<UnifiedCatalogItemDto>>.BadRequest("EndDate must be after StartDate.");
            }

            var vertical = NormalizeVertical(filter.Vertical);
            if (vertical == null)
            {
                return ServiceResult<PagedResultDto<UnifiedCatalogItemDto>>.BadRequest(
                    "Vertical must be one of: all, package, stay, transport.");
            }

            var searchQuery = !string.IsNullOrWhiteSpace(filter.Q) ? filter.Q : filter.Search;
            var effectiveSort = !string.IsNullOrWhiteSpace(filter.Sort) ? filter.Sort : filter.SortBy;
            var combined = new List<UnifiedCatalogItemDto>();

            if (vertical is "all" or "package")
            {
                var pkgResult = await _packageRepository.SearchAsync(new PackageFilterDto
                {
                    Search = searchQuery,
                    City = filter.City,
                    Country = filter.Country,
                    PackageType = vertical == "package" ? filter.Type : null,
                    Tag = filter.Tag,
                    Tier = filter.Tier,
                    MinPrice = filter.MinPrice,
                    MaxPrice = filter.MaxPrice,
                    Guests = filter.Guests,
                    MinRating = filter.MinRating,
                    TravelStartDate = filter.StartDate,
                    TravelEndDate = filter.EndDate,
                    ActiveOnly = true,
                    Page = 1,
                    PageSize = 100
                }, cancellationToken);

                var pkgItems = pkgResult.Items.Select(DtoMapper.ToUnifiedDto);
                if (vertical == "all" && !string.IsNullOrWhiteSpace(filter.Type))
                {
                    var t = filter.Type.Trim();
                    pkgItems = pkgItems.Where(i => i.Type.Contains(t, StringComparison.OrdinalIgnoreCase));
                }
                combined.AddRange(pkgItems);
            }

            if (vertical is "all" or "stay")
            {
                var stayResult = await _hotelRepository.SearchAsync(new HotelFilterDto
                {
                    Search = searchQuery,
                    City = filter.City,
                    Country = filter.Country,
                    PropertyType = filter.Type,
                    MinPrice = filter.MinPrice,
                    MaxPrice = filter.MaxPrice,
                    Guests = filter.Guests,
                    Rooms = filter.Rooms,
                    MinRating = filter.MinRating.HasValue ? (int)Math.Floor(filter.MinRating.Value) : null,
                    CheckInDate = filter.StartDate,
                    CheckOutDate = filter.EndDate,
                    FreeCancellation = filter.FreeCancellation,
                    PayAtProperty = filter.PayAtProperty,
                    BreakfastIncluded = filter.BreakfastIncluded,
                    HasWifi = filter.HasWifi,
                    HasPool = filter.HasPool,
                    BeachAccess = filter.BeachAccess,
                    FamilyRooms = filter.FamilyRooms,
                    PetFriendly = filter.PetFriendly,
                    OnlyAvailable = true,
                    Page = 1,
                    PageSize = 100
                }, cancellationToken);

                combined.AddRange(stayResult.Items.Select(DtoMapper.ToUnifiedDto));
            }

            if (vertical is "all" or "transport")
            {
                var vehicleResult = await _vehicleRepository.SearchAsync(new VehicleFilterDto
                {
                    Search = searchQuery,
                    City = filter.City,
                    VehicleType = filter.Type,
                    Origin = filter.Origin,
                    Destination = filter.Destination,
                    MaxStops = filter.MaxStops,
                    MinPrice = filter.MinPrice,
                    MaxPrice = filter.MaxPrice,
                    MinSeats = filter.Guests,
                    MinRating = filter.MinRating,
                    GearIncluded = filter.GearIncluded,
                    InstantConfirmation = filter.InstantConfirmation,
                    PickupDate = filter.StartDate,
                    ReturnDate = filter.EndDate,
                    OnlyAvailable = true,
                    Page = 1,
                    PageSize = 100
                }, cancellationToken);

                combined.AddRange(vehicleResult.Items.Select(DtoMapper.ToUnifiedDto));
            }

            IEnumerable<UnifiedCatalogItemDto> ordered = (effectiveSort?.Trim().ToLowerInvariant()) switch
            {
                "price_asc" => combined.OrderBy(i => i.Price).ThenBy(i => i.Vertical).ThenBy(i => i.Id),
                "price_desc" => combined.OrderByDescending(i => i.Price).ThenBy(i => i.Vertical).ThenBy(i => i.Id),
                "price" => (filter.SortDescending ? combined.OrderByDescending(i => i.Price) : combined.OrderBy(i => i.Price)).ThenBy(i => i.Id),
                "rating_desc" or "rating" => combined.OrderByDescending(i => i.ReviewScore ?? i.Rating * 2m).ThenBy(i => i.Price).ThenBy(i => i.Id),
                "rating_asc" => combined.OrderBy(i => i.ReviewScore ?? i.Rating * 2m).ThenBy(i => i.Id),
                "name" => combined.OrderBy(i => i.Title, StringComparer.OrdinalIgnoreCase).ThenBy(i => i.Id),
                _ => combined.OrderByDescending(i => i.IsFeatured).ThenByDescending(i => i.ReviewScore ?? i.Rating * 2m).ThenBy(i => i.Price).ThenBy(i => i.Id)
            };

            var totalCount = combined.Count;
            var page = Math.Max(1, filter.Page);
            var pageSize = Math.Clamp(filter.PageSize, 1, 100);
            var pagedItems = ordered
                .Skip((page - 1) * pageSize)
                .Take(pageSize)
                .ToList();

            return ServiceResult<PagedResultDto<UnifiedCatalogItemDto>>.Ok(new PagedResultDto<UnifiedCatalogItemDto>
            {
                Items = pagedItems,
                TotalCount = totalCount,
                Page = page,
                PageSize = pageSize
            });
        }

        public async Task<ServiceResult<UnifiedCatalogItemDto>> GetUnifiedItemByIdAsync(
            string vertical,
            int id,
            CancellationToken cancellationToken = default)
        {
            if (id <= 0)
            {
                return ServiceResult<UnifiedCatalogItemDto>.BadRequest("Item ID must be a positive integer.");
            }

            var normalized = NormalizeVertical(vertical);
            switch (normalized)
            {
                case "package":
                    var pkg = await _packageRepository.GetByIdAsync(id, cancellationToken);
                    return pkg == null
                        ? ServiceResult<UnifiedCatalogItemDto>.NotFound($"Package with ID {id} was not found.")
                        : ServiceResult<UnifiedCatalogItemDto>.Ok(DtoMapper.ToUnifiedDto(pkg));

                case "stay":
                    var hotel = await _hotelRepository.GetByIdAsync(id, cancellationToken);
                    return hotel == null
                        ? ServiceResult<UnifiedCatalogItemDto>.NotFound($"Stay with ID {id} was not found.")
                        : ServiceResult<UnifiedCatalogItemDto>.Ok(DtoMapper.ToUnifiedDto(hotel));

                case "transport":
                    var vehicle = await _vehicleRepository.GetByIdAsync(id, cancellationToken);
                    return vehicle == null
                        ? ServiceResult<UnifiedCatalogItemDto>.NotFound($"Transport option with ID {id} was not found.")
                        : ServiceResult<UnifiedCatalogItemDto>.Ok(DtoMapper.ToUnifiedDto(vehicle));

                default:
                    return ServiceResult<UnifiedCatalogItemDto>.BadRequest("Vertical must be one of: package, stay, transport.");
            }
        }

        public async Task<CatalogFacetsDto> GetCatalogFacetsAsync(
            CancellationToken cancellationToken = default)
        {
            var packages = (await _packageRepository.GetAllAsync(cancellationToken))
                .Where(p => p.IsActive && p.IsAvailable)
                .ToList();
            var stays = (await _hotelRepository.GetAllAsync(cancellationToken))
                .Where(h => h.IsAvailable)
                .ToList();
            var vehicles = (await _vehicleRepository.GetAllAsync(cancellationToken))
                .Where(v => v.IsAvailable)
                .ToList();

            var allCities = packages.Select(p => p.City ?? p.Destination)
                .Concat(stays.Select(h => h.City))
                .Concat(vehicles.Select(v => v.City ?? v.Origin ?? string.Empty))
                .Where(c => !string.IsNullOrWhiteSpace(c))
                .GroupBy(c => c.Trim(), StringComparer.OrdinalIgnoreCase)
                .Select(g => new FacetCountDto { Value = g.First().Trim(), Count = g.Count() })
                .OrderByDescending(f => f.Count)
                .ThenBy(f => f.Value)
                .ToList();

            var allCountries = packages.Select(p => p.Country)
                .Concat(stays.Select(h => h.Country))
                .Where(c => !string.IsNullOrWhiteSpace(c))
                .GroupBy(c => c!.Trim(), StringComparer.OrdinalIgnoreCase)
                .Select(g => new FacetCountDto { Value = g.First()!.Trim(), Count = g.Count() })
                .OrderByDescending(f => f.Count)
                .ThenBy(f => f.Value)
                .ToList();

            var propertyTypes = stays
                .Where(h => !string.IsNullOrWhiteSpace(h.PropertyType))
                .GroupBy(h => h.PropertyType.Trim(), StringComparer.OrdinalIgnoreCase)
                .Select(g => new FacetCountDto { Value = g.First().PropertyType.Trim(), Count = g.Count() })
                .OrderByDescending(f => f.Count)
                .ThenBy(f => f.Value)
                .ToList();

            var vehicleTypes = vehicles
                .Where(v => !string.IsNullOrWhiteSpace(v.VehicleType))
                .GroupBy(v => v.VehicleType.Trim(), StringComparer.OrdinalIgnoreCase)
                .Select(g => new FacetCountDto { Value = g.First().VehicleType.Trim(), Count = g.Count() })
                .OrderByDescending(f => f.Count)
                .ThenBy(f => f.Value)
                .ToList();

            var packageTags = packages
                .Where(p => !string.IsNullOrWhiteSpace(p.Tags))
                .SelectMany(p => p.Tags!.Split(',', StringSplitOptions.RemoveEmptyEntries | StringSplitOptions.TrimEntries))
                .GroupBy(t => t, StringComparer.OrdinalIgnoreCase)
                .Select(g => new FacetCountDto { Value = g.Key.ToLowerInvariant(), Count = g.Count() })
                .OrderByDescending(f => f.Count)
                .ThenBy(f => f.Value)
                .ToList();

            var packageTiers = packages
                .Where(p => !string.IsNullOrWhiteSpace(p.Tier))
                .GroupBy(p => p.Tier.Trim(), StringComparer.OrdinalIgnoreCase)
                .Select(g => new FacetCountDto { Value = g.First().Tier.Trim(), Count = g.Count() })
                .OrderByDescending(f => f.Count)
                .ToList();

            var allPrices = packages.Select(p => p.Price)
                .Concat(stays.Select(h => h.Price))
                .Concat(vehicles.Select(v => v.PricePerDay > 0 ? v.PricePerDay : v.RatePerHour * 8m))
                .ToList();

            return new CatalogFacetsDto
            {
                TotalItems = packages.Count + stays.Count + vehicles.Count,
                Verticals = new[]
                {
                    new FacetCountDto { Value = "package", Count = packages.Count },
                    new FacetCountDto { Value = "stay", Count = stays.Count },
                    new FacetCountDto { Value = "transport", Count = vehicles.Count }
                },
                Cities = allCities,
                Countries = allCountries,
                PropertyTypes = propertyTypes,
                VehicleTypes = vehicleTypes,
                PackageTags = packageTags,
                PackageTiers = packageTiers,
                PriceRange = new PriceRangeDto
                {
                    Min = allPrices.Count > 0 ? allPrices.Min() : 0m,
                    Max = allPrices.Count > 0 ? allPrices.Max() : 0m
                }
            };
        }

        private static string? NormalizeVertical(string? raw)
        {
            if (string.IsNullOrWhiteSpace(raw))
            {
                return "all";
            }

            return raw.Trim().ToLowerInvariant() switch
            {
                "all" => "all",
                "package" or "packages" => "package",
                "stay" or "stays" or "hotel" or "hotels" => "stay",
                "transport" or "vehicle" or "vehicles" => "transport",
                _ => null
            };
        }
    }
}
