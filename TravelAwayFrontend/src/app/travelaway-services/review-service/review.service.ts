import { Injectable } from '@angular/core';
import { HttpClient, HttpErrorResponse } from '@angular/common/http';
import { Observable, throwError } from 'rxjs';
import { catchError } from 'rxjs/operators';
import { API_BASE_URL } from '../../core/api.config';
import {
  ICreateReviewRequest,
  IReview,
  IReviewSummary,
  ReviewItemType
} from '../../travelaway-interfaces/customer-interface/review';
import { extractHttpErrorMessage } from '../customer-service/customer.service';

@Injectable({
  providedIn: 'root'
})
export class ReviewService {
  private readonly baseUrl = `${API_BASE_URL}/reviews`;

  constructor(private http: HttpClient) { }

  getItemReviews(itemType: ReviewItemType, itemId: number): Observable<IReviewSummary> {
    return this.http.get<IReviewSummary>(`${this.baseUrl}/${itemType}/${itemId}`).pipe(
      catchError(this.handleError)
    );
  }

  submitReview(payload: ICreateReviewRequest): Observable<IReview> {
    return this.http.post<IReview>(this.baseUrl, payload).pipe(
      catchError(this.handleError)
    );
  }

  private handleError = (error: HttpErrorResponse): Observable<never> => {
    return throwError(() => new Error(extractHttpErrorMessage(error)));
  };
}
