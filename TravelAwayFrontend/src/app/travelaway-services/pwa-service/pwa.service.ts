import { Injectable } from '@angular/core';
import { BehaviorSubject, Observable, Subject } from 'rxjs';

interface BeforeInstallPromptEvent extends Event {
  prompt(): Promise<void>;
  readonly userChoice: Promise<{ outcome: 'accepted' | 'dismissed'; platform: string }>;
}

const IOS_HINT_DISMISSED_KEY = 'travelaway_ios_install_dismissed';

@Injectable({
  providedIn: 'root'
})
export class PwaService {
  private deferredPrompt: BeforeInstallPromptEvent | null = null;

  private readonly canInstallSubject = new BehaviorSubject<boolean>(false);
  private readonly isOnlineSubject = new BehaviorSubject<boolean>(
    typeof navigator !== 'undefined' ? navigator.onLine !== false : true
  );
  private readonly offlinePreviewSubject = new BehaviorSubject<boolean>(false);
  private readonly showIosHintSubject = new BehaviorSubject<boolean>(false);
  private readonly retryLiveSubject = new Subject<void>();

  readonly canInstall$: Observable<boolean> = this.canInstallSubject.asObservable();
  readonly isOnline$: Observable<boolean> = this.isOnlineSubject.asObservable();
  readonly offlinePreviewMode$: Observable<boolean> = this.offlinePreviewSubject.asObservable();
  readonly showIosHint$: Observable<boolean> = this.showIosHintSubject.asObservable();
  readonly retryLiveRequested$: Observable<void> = this.retryLiveSubject.asObservable();

  constructor() {
    if (typeof window !== 'undefined') {
      window.addEventListener('beforeinstallprompt', (event: Event) => {
        event.preventDefault();
        this.deferredPrompt = event as BeforeInstallPromptEvent;
        this.canInstallSubject.next(true);
      });

      window.addEventListener('appinstalled', () => {
        this.deferredPrompt = null;
        this.canInstallSubject.next(false);
        this.showIosHintSubject.next(false);
      });

      window.addEventListener('online', () => {
        this.isOnlineSubject.next(true);
      });

      window.addEventListener('offline', () => {
        this.isOnlineSubject.next(false);
      });

      this.detectIosSafariHint();
    }
  }

  get isOnline(): boolean {
    return this.isOnlineSubject.value;
  }

  get isOfflinePreview(): boolean {
    return this.offlinePreviewSubject.value;
  }

  setOfflinePreviewMode(active: boolean): void {
    if (this.offlinePreviewSubject.value !== active) {
      this.offlinePreviewSubject.next(active);
    }
  }

  requestRetryLive(): void {
    this.setOfflinePreviewMode(false);
    this.retryLiveSubject.next();
  }

  async promptInstall(): Promise<'accepted' | 'dismissed' | 'unavailable'> {
    if (!this.deferredPrompt) {
      return 'unavailable';
    }
    await this.deferredPrompt.prompt();
    const choice = await this.deferredPrompt.userChoice;
    this.deferredPrompt = null;
    this.canInstallSubject.next(false);
    return choice.outcome;
  }

  dismissIosHint(): void {
    this.showIosHintSubject.next(false);
    try {
      localStorage.setItem(IOS_HINT_DISMISSED_KEY, '1');
    } catch {
      // ignore storage restrictions
    }
  }

  private detectIosSafariHint(): void {
    try {
      if (localStorage.getItem(IOS_HINT_DISMISSED_KEY) === '1') {
        return;
      }
    } catch {
      // ignore
    }

    const ua = typeof navigator !== 'undefined' ? navigator.userAgent : '';
    const isIos = /iPhone|iPad|iPod/i.test(ua);
    const isStandalone =
      (typeof window !== 'undefined' && window.matchMedia && window.matchMedia('(display-mode: standalone)').matches) ||
      (typeof navigator !== 'undefined' && (navigator as any).standalone === true);

    if (isIos && !isStandalone) {
      this.showIosHintSubject.next(true);
    }
  }
}
