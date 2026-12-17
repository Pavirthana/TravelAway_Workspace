import { Component, OnInit } from '@angular/core';
import { NgForm } from '@angular/forms';
import { CustomerService } from '../travelaway-services/customer-service/customer.service';
import { ToastService } from '../travelaway-services/toast-service/toast.service';
import { IContact } from '../travelaway-interfaces/customer-interface/booking';

@Component({
  selector: 'app-contact',
  standalone: false,
  templateUrl: './contact.component.html',
  styleUrls: ['./contact.component.css']
})
export class ContactComponent implements OnInit {
  name: string = '';
  email: string = '';
  phoneNumber: string = '';
  subject: string = '';
  message: string = '';

  isSubmitting: boolean = false;
  errorMsg: string = '';
  submittedTicket: IContact | null = null;

  readonly emailPattern = '^[^\\s@]+@[^\\s@]+\\.[^\\s@]{2,}$';

  constructor(
    private customerService: CustomerService,
    private toastService: ToastService
  ) { }

  ngOnInit(): void {
    const raw = sessionStorage.getItem('userDetails');
    if (raw) {
      try {
        const user = JSON.parse(raw);
        this.name = user.fullName || `${user.firstName || ''} ${user.lastName || ''}`.trim();
        this.email = user.email || user.emailId || '';
        this.phoneNumber = user.phoneNumber || (user.contactno ? String(user.contactno) : '');
      } catch {
        // Ignore malformed session entry
      }
    }
  }

  submitContact(form: NgForm): void {
    this.errorMsg = '';
    this.submittedTicket = null;

    if (!form.valid) {
      this.errorMsg = 'Please fill in all required fields before sending your inquiry.';
      return;
    }

    this.isSubmitting = true;
    this.customerService.submitContact({
      name: this.name.trim(),
      email: this.email.trim(),
      phoneNumber: this.phoneNumber.trim() || undefined,
      subject: this.subject.trim(),
      message: this.message.trim()
    }).subscribe({
      next: (ticket) => {
        this.isSubmitting = false;
        this.submittedTicket = ticket;
        this.subject = '';
        this.message = '';
        form.control.markAsPristine();
        form.control.markAsUntouched();
        this.toastService.success('Your support inquiry has been received.', 'Message Sent');
      },
      error: (err: Error) => {
        this.isSubmitting = false;
        this.errorMsg = err.message || 'Unable to submit your inquiry right now. Please try again.';
        this.toastService.error(this.errorMsg, 'Submission Failed');
      }
    });
  }
}
