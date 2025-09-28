import { Component } from '@angular/core';
import { Product } from '../../model/product.model';
import { ProductService } from '../../services/product.service';
import { FormsModule } from '@angular/forms';
import { QRCodeComponent } from 'angularx-qrcode';
import { CommonModule } from '@angular/common';
import { MatIconModule } from '@angular/material/icon';

@Component({
  selector: 'app-home-screen',
  standalone: true,
  imports: [FormsModule, QRCodeComponent, CommonModule, MatIconModule],
  templateUrl: './home-screen.component.html',
  styleUrl: './home-screen.component.scss',
})
export class HomeScreenComponent {
  // State variables
  productCode: string = '';
  products: Product[] = [];
  isLoading: boolean = false;
  isQRModalOpen: boolean = false;
  isDeleteModalOpen: boolean = false; // เพิ่ม state สำหรับ delete modal
  qrCodeContent: string = '';
  productToDelete: Product | null = null; // เก็บ product ที่จะลบ
  isErrorModalOpen: boolean = false; // เพิ่ม state สำหรับ error modal

  // UI state
  successMessage: string = '';
  errorMessage: string = '';
  isInitialLoad: boolean = true;

  constructor(private productService: ProductService) {}

  ngOnInit(): void {
    this.loadProducts();
  }

  // Input Formatting
  formatProductCodeInput(): void {
    const cleanValue = this.productCode.replace(/-/g, '').toUpperCase();
    let formattedValue = '';

    for (let i = 0; i < cleanValue.length; i++) {
      if (i > 0 && i % 5 === 0) {
        formattedValue += '-';
      }
      formattedValue += cleanValue[i];
    }

    this.productCode = formattedValue;
  }

  // Product Management
  addProduct(): void {
    this.clearMessages();

    if (!this.validateProductForm()) {
      return;
    }

    this.isLoading = true;

    this.productService.createProduct({ code: this.productCode }).subscribe({
      next: (response) => {
        this.isLoading = false;
        this.handleAddProductResponse(response);
      },
      error: (error) => {
        this.isLoading = false;
        this.errorMessage = 'Error occurred while adding product';
        console.error('Add product error:', error);
      },
    });
  }

  private validateProductForm(): boolean {
    if (!this.productCode.trim()) {
      this.errorMessage = 'Please enter product code';
      return false;
    }

    if (!this.productService.validateProductCode(this.productCode)) {
      this.errorMessage =
        'Invalid product code format. Required format: XXXXX-XXXXX-XXXXX-XXXXX-XXXXX-XXXXX';
      return false;
    }

    return true;
  }

  private handleAddProductResponse(response: any): void {
    if (response.success) {
      this.successMessage = `Product code "${this.productCode}" added successfully`;
      this.productCode = '';
      this.loadProducts();
      this.clearMessageAfterDelay(this.successMessage, 3000);
    } else {
      this.errorMessage = response.message || 'Failed to add product';
    }
  }

  generateProductCode(): void {
    this.productCode = this.productService.generateProductCode();
  }

  handleKeyPress(event: KeyboardEvent): void {
    if (event.key === 'Enter') {
      this.addProduct();
    }
  }

  // Product List Operations
  loadProducts(): void {
    this.isLoading = true;

    this.productService.getProducts().subscribe({
      next: (response) => {
        if (response.success && response.data) {
          this.products = response.data;
        }
        this.isLoading = false;
      },
      error: (error) => {
        console.error('Error loading products:', error);
        this.isLoading = false;
        this.errorMessage = 'Error loading products';
      },
    });
  }

  // Open delete confirmation modal
  openDeleteModal(product: Product): void {
    this.productToDelete = product;
    this.isDeleteModalOpen = true;
  }

  // Close delete confirmation modal
  closeDeleteModal(): void {
    this.isDeleteModalOpen = false;
    this.productToDelete = null;
  }

  // Delete a product
  confirmDelete(): void {
    if (!this.productToDelete) return;

    const productId = this.productToDelete.id; // ✅ เก็บไว้ก่อน

    this.isLoading = true;
    this.closeDeleteModal(); // ❌ ตอนนี้ไม่กระทบแล้ว

    this.productService.deleteProduct(productId).subscribe({
      next: (response) => {
        if (response.success) {
          this.products = this.products.filter((p) => p.id !== productId);
          this.showSuccess(response.message || 'Product deleted successfully');
        } else {
          this.showError(response.message || 'Failed to delete product');
        }
        this.isLoading = false;
        this.productToDelete = null;
      },
      error: (error) => {
        console.error('Delete product error:', error);
        this.showError('Error occurred while deleting product');
        this.isLoading = false;
      },
    });
  }

  // QR Code Operations
  showQRCode(productCode: string): void {
    this.openQRCodeModal(productCode);
  }

  openQRCodeModal(code: string): void {
    this.qrCodeContent = code;
    this.isQRModalOpen = true;
  }

  closeQRCodeModal(): void {
    this.isQRModalOpen = false;
    this.qrCodeContent = '';
  }

  // Utility Methods
  private clearMessages(): void {
    this.errorMessage = '';
    this.successMessage = '';
  }

  private clearMessageAfterDelay(message: string, delay: number): void {
    setTimeout(() => {
      if (this.successMessage === message) {
        this.successMessage = '';
      }
    }, delay);
  }

  // Getters for template
  get productCount(): number {
    return this.products.length;
  }

  get hasProducts(): boolean {
    return this.products.length > 0;
  }

  get showLoading(): boolean {
    return this.isLoading;
  }

  get showEmptyState(): boolean {
    return !this.isLoading && !this.hasProducts;
  }

  get addButtonText(): string {
    return this.isLoading ? 'Adding...' : 'Add Product Code';
  }

  get isFormValid(): boolean {
    return (
      this.productCode.trim().length > 0 &&
      this.productService.validateProductCode(this.productCode)
    );
  }

  // Simulate API call
  private simulateApiCall(): Promise<void> {
    return new Promise((resolve) => {
      setTimeout(() => {
        resolve();
      }, 800);
    });
  }

  // Show success message
  private showSuccess(message: string): void {
    this.successMessage = message;
    setTimeout(() => {
      this.successMessage = '';
    }, 5000);
  }

  // Show error message
  private showError(message: string): void {
    this.errorMessage = message;
  }

  // Hide error message
  private hideError(): void {
    this.errorMessage = '';
  }

  // Show error modal
  showErrorModal(message: string): void {
    this.errorMessage = message;
    this.isErrorModalOpen = true;
  }

  // Close error modal
  closeErrorModal(): void {
    this.isErrorModalOpen = false;
    this.errorMessage = '';
  }
}
