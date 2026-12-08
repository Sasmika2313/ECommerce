
import { ComponentFixture, TestBed } from '@angular/core/testing';
import { of } from 'rxjs';
import { Home } from './home';
import { ProductService } from '../../core/services/product.service';

describe('Home', () => {
  let component: Home;
  let fixture: ComponentFixture<Home>;

  const mockProducts = [
    {
      productId: 1,
      productName: 'Laptop',
      description: 'A test laptop',
      price: 50000,
      stock: 10,
      isActive: true,
      categoryId: 1,
      categoryName: 'Electronics'
    }
  ];

  beforeEach(async () => {
    await TestBed.configureTestingModule({
      imports: [Home],
      providers: [
        {
          provide: ProductService,
          useValue: {
            getAll: () => of(mockProducts)
          }
        }
      ]
    }).compileComponents();

    fixture = TestBed.createComponent(Home);
    component = fixture.componentInstance;
    fixture.detectChanges();
  });

  it('should create', () => {
    expect(component).toBeTruthy();
  });

  it('should load products', () => {
    expect(component.products.length).toBe(1);
    expect(component.products[0].productName).toBe('Laptop');
    expect(component.isLoading).toBe(false);
  });

  it('should filter products by name', () => {
    component.searchTerm = 'laptop';

    expect(component.filteredProducts.length).toBe(1);
  });

  it('should show no products for an unmatched search', () => {
    component.searchTerm = 'phone';

    expect(component.filteredProducts.length).toBe(0);
  });
});
