import { MatToolbarModule } from '@angular/material/toolbar';
import { MatChipsModule } from '@angular/material/chips';
import { Component, OnInit, inject } from '@angular/core';
import { CommonModule } from '@angular/common';
import { FormsModule } from '@angular/forms';
import { switchMap } from 'rxjs/operators';

import { MatTableModule } from '@angular/material/table';
import { MatCardModule } from '@angular/material/card';
import { MatButtonModule } from '@angular/material/button';
import { MatIconModule } from '@angular/material/icon';
import { MatFormFieldModule } from '@angular/material/form-field';
import { MatInputModule } from '@angular/material/input';
import { MatSelectModule } from '@angular/material/select';
import { MatDatepickerModule } from '@angular/material/datepicker';
import { MatNativeDateModule } from '@angular/material/core';
import { MatDividerModule } from '@angular/material/divider';
import { MatTooltipModule } from '@angular/material/tooltip';
import { MatProgressSpinnerModule } from '@angular/material/progress-spinner';
import { finalize } from 'rxjs/operators';

import { ApiService } from '../api.service';
import { Movement, Product, CreateMovementDto } from '../models';

type MovementFilter = {
  productCode?: number;
  text?: string;
  dateFrom?: string;
  dateTo?: string;
};

@Component({
  selector: 'app-movements',
  standalone: true,
  imports: [
    CommonModule, FormsModule,
    MatTableModule, MatCardModule, MatButtonModule, MatIconModule,
    MatFormFieldModule, MatInputModule, MatSelectModule,
    MatDatepickerModule, MatNativeDateModule, MatDividerModule, MatTooltipModule,
    MatToolbarModule, MatChipsModule, MatProgressSpinnerModule
  ],
  templateUrl: './movements.html',
  styleUrls: ['./movements.scss']
})

export class Movements implements OnInit {

  private api = inject(ApiService);

  displayed: string[] = ['date', 'productCode', 'description', 'quantity', 'actions'];
  rows: Movement[] = [];


  public filter: MovementFilter = {
    productCode: undefined,
    text: '',
    dateFrom: '',
    dateTo: ''
  };


  form: CreateMovementDto = {
    productCode: undefined as unknown as number,
    description: '',
    date: new Date().toISOString(),
    quantity: 0
  };

  products: Product[] = [];
  selectedProductStock = 0;
  isLoading = false;

  ngOnInit(): void {
    this.loadProducts();
    this.search();
  }


  private loadProducts(): void {
    this.api.listProducts().subscribe({
      next: (ps: Product[]) => { this.products = ps; },
      error: (err: any) => console.error('Erro ao carregar produtos', err)
    });
  }


  search(): void {
    this.isLoading = true;

    const f = {
      productCode: this.filter.productCode ?? undefined,
      text: this.filter.text?.trim() || undefined,
      dateFrom: this.filter.dateFrom,
      dateTo: this.filter.dateTo
    };

    this.api.listMovements(f).subscribe({
      next: (r: Movement[]) => { this.rows = r; this.isLoading = false; },
      error: (err: any) => { console.error('Erro ao listar movimentos', err); this.isLoading = false; }
    });
  }


  onProductChange(): void {
    const p = this.products.find(x => x.productCode === this.form.productCode);
    this.selectedProductStock = p?.currentStock ?? 0;
  }


  toIso(value: any): string | undefined {
    if (!value) { return undefined; }
    const d = value instanceof Date ? value : new Date(value);

    return new Date(Date.UTC(d.getFullYear(), d.getMonth(), d.getDate())).toISOString();
  }


  create(): void {
  const dto: CreateMovementDto = {
    productCode: this.form.productCode!,
    description: this.form.description,
    date: this.form.date,
    quantity: this.form.quantity
  };

  this.api.createMovement(dto).pipe(
    switchMap(() => {
      return this.api.listProducts();
    })
  ).subscribe({
    next: (updatedProducts: Product[]) => {
      console.log('Produtos atualizados recebidos!', updatedProducts);

      this.products = updatedProducts;
      this.onProductChange();

      this.form.description = '';
      this.form.quantity = 0;

      this.filter = {
        productCode: undefined,
        text: '',
        dateFrom: '',
        dateTo: ''
      };

      this.search();
    },
    error: (err: any) => {
      console.error('Erro ao criar movimento ou recarregar produtos', err);
    }
  });
}

  loadMovements(): void {
    this.api.listMovements(this.filter).subscribe({
      next: (res) => { this.rows = res; },
      error: (err) => console.error('Erro ao listar movimentos', err)
    });
  }

  onReverse(movement: Movement): void {
    
    if (!movement.id || movement.isReversing) {
      return;
    }    
    movement.isReversing = true;
    
    this.api.reverseMovement(movement.id).pipe(
      
      switchMap(() => {
        return this.api.listProducts();
      }),
      
      finalize(() => movement.isReversing = false)
    ).subscribe({
      
      next: (updatedProducts: Product[]) => {
        console.log('Estorno concluído. Produtos atualizados recebidos!', updatedProducts);
        
        this.products = updatedProducts;
        
        this.onProductChange();
        
        this.search();
      },
      error: (err: any) => {
        console.error('Falha ao estornar ou recarregar produtos', err);
      }
    });
  }
}



