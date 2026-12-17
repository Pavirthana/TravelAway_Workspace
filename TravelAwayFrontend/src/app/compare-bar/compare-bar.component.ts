import { Component, EventEmitter, Input, OnDestroy, OnInit, Output } from '@angular/core';
import { Subscription } from 'rxjs';
import {
  CompareCategory,
  CompareService,
  ICompareItem
} from '../travelaway-services/compare-service/compare.service';

@Component({
  selector: 'app-compare-bar',
  standalone: false,
  templateUrl: './compare-bar.component.html',
  styleUrls: ['./compare-bar.component.css']
})
export class CompareBarComponent implements OnInit, OnDestroy {
  @Input() category: CompareCategory = 'Package';
  @Input() actionLabel: string = 'Select';
  @Output() selectItem = new EventEmitter<ICompareItem>();

  items: ICompareItem[] = [];
  isModalOpen: boolean = false;
  private sub?: Subscription;

  constructor(private compareService: CompareService) { }

  ngOnInit(): void {
    this.sub = this.compareService.getItems$(this.category).subscribe(list => {
      this.items = list;
      if (this.items.length === 0) {
        this.isModalOpen = false;
      }
    });
  }

  ngOnDestroy(): void {
    this.sub?.unsubscribe();
  }

  get featureLabels(): string[] {
    const labels: string[] = [];
    for (const item of this.items) {
      for (const feat of item.features) {
        if (!labels.includes(feat.label)) {
          labels.push(feat.label);
        }
      }
    }
    return labels;
  }

  get lowestPrice(): number | null {
    if (this.items.length < 2) {
      return null;
    }
    return Math.min(...this.items.map(i => i.price));
  }

  get highestRating(): number | null {
    if (this.items.length < 2) {
      return null;
    }
    return Math.max(...this.items.map(i => i.rating));
  }

  getFeatureValue(item: ICompareItem, label: string): string {
    const match = item.features.find(f => f.label === label);
    return match ? match.value : '—';
  }

  openModal(): void {
    if (this.items.length >= 2) {
      this.isModalOpen = true;
    }
  }

  closeModal(): void {
    this.isModalOpen = false;
  }

  removeItem(id: number): void {
    this.compareService.remove(this.category, id);
  }

  clearAll(): void {
    this.compareService.clear(this.category);
    this.isModalOpen = false;
  }

  onAction(item: ICompareItem): void {
    this.isModalOpen = false;
    this.selectItem.emit(item);
  }
}
