import { Component, OnInit } from '@angular/core';
import { Router } from '@angular/router';

@Component({
  selector: 'app-header',
  standalone: false,
  templateUrl: './header.component.html',
  styleUrls: ['./header.component.css']
})
export class HeaderComponent implements OnInit {
  admin: boolean = false;
  customer: boolean = false;
  normal: boolean = true;

  constructor(private router: Router) { }

  ngOnInit(): void {
    const role = sessionStorage.getItem("Role");
    if (role) {
      if (role.includes("Customer")) {
        this.customer = true;
        this.admin = false;
        this.normal = false;
      } else if (role.includes("Admin")) {
        this.admin = true;
        this.customer = false;
        this.normal = false;
      }
    } else {
      this.normal = true;
      this.customer = false;
      this.admin = false;
    }
  }

  logout() {
    sessionStorage.clear();
    this.customer = false;
    this.admin = false;
    this.normal = true;
    this.router.navigate(['/home']);
  }
}
