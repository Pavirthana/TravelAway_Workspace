import { Component, OnInit } from '@angular/core';
import { AuthService } from '../travelaway-services/auth-service/auth.service';

@Component({
  selector: 'app-footer',
  standalone: false,
  templateUrl: './footer.component.html',
  styleUrls: ['./footer.component.css']
})
export class FooterComponent implements OnInit {
  readonly currentYear: number = new Date().getFullYear();

  constructor(private authService: AuthService) { }

  ngOnInit(): void { }

  get isAdmin(): boolean {
    return this.authService.isAdmin();
  }

  get isCustomer(): boolean {
    return this.authService.isCustomer();
  }

  get isGuest(): boolean {
    return !this.authService.isAuthenticated();
  }
}
