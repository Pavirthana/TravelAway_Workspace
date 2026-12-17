import { Injectable } from '@angular/core';
import { BehaviorSubject, Observable } from 'rxjs';

export type ToastType = 'success' | 'error' | 'info' | 'warning';

export interface IToastMessage {
  id: number;
  type: ToastType;
  title?: string;
  message: string;
  durationMs: number;
}

@Injectable({
  providedIn: 'root'
})
export class ToastService {
  private readonly maxToasts = 4;
  private nextId = 1;
  private readonly timers = new Map<number, ReturnType<typeof setTimeout>>();
  private readonly toastsSubject = new BehaviorSubject<IToastMessage[]>([]);

  readonly toasts$: Observable<IToastMessage[]> = this.toastsSubject.asObservable();

  show(type: ToastType, message: string, title?: string, durationMs: number = 4000): number {
    const trimmed = (message || '').trim();
    if (!trimmed) {
      return 0;
    }

    const id = this.nextId++;
    const toast: IToastMessage = { id, type, title, message: trimmed, durationMs };
    const current = this.toastsSubject.value;
    const trimmedQueue = current.length >= this.maxToasts
      ? current.slice(current.length - (this.maxToasts - 1))
      : current;

    this.toastsSubject.next([...trimmedQueue, toast]);

    if (durationMs > 0) {
      const timer = setTimeout(() => this.dismiss(id), durationMs);
      this.timers.set(id, timer);
    }

    return id;
  }

  success(message: string, title: string = 'Success', durationMs: number = 4000): number {
    return this.show('success', message, title, durationMs);
  }

  error(message: string, title: string = 'Something went wrong', durationMs: number = 5500): number {
    return this.show('error', message, title, durationMs);
  }

  info(message: string, title?: string, durationMs: number = 3500): number {
    return this.show('info', message, title, durationMs);
  }

  warning(message: string, title?: string, durationMs: number = 4500): number {
    return this.show('warning', message, title, durationMs);
  }

  dismiss(id: number): void {
    const timer = this.timers.get(id);
    if (timer) {
      clearTimeout(timer);
      this.timers.delete(id);
    }

    const next = this.toastsSubject.value.filter(t => t.id !== id);
    if (next.length !== this.toastsSubject.value.length) {
      this.toastsSubject.next(next);
    }
  }

  clear(): void {
    this.timers.forEach(timer => clearTimeout(timer));
    this.timers.clear();
    this.toastsSubject.next([]);
  }
}
