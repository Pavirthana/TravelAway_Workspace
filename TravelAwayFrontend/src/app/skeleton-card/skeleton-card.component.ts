import { Component, Input } from '@angular/core';

@Component({
  selector: 'app-skeleton-card',
  standalone: false,
  templateUrl: './skeleton-card.component.html',
  styleUrls: ['./skeleton-card.component.css']
})
export class SkeletonCardComponent {
  @Input() variant: 'grid' | 'list' | 'detail' = 'grid';
}
