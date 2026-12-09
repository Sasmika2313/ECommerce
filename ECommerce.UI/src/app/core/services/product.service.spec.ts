
import { TestBed } from '@angular/core/testing';
import {
  HttpTestingController,
  provideHttpClientTesting
} from '@angular/common/http/testing';
import { provideHttpClient } from '@angular/common/http';

import { ProductService } from './product.service';

describe('ProductService', () => {
  let service: ProductService;
  let httpMock: HttpTestingController;

  const apiUrl = 'http://localhost:5139/api/product';

  beforeEach(() => {
    TestBed.configureTestingModule({
      providers: [
        ProductService,
        provideHttpClient(),
        provideHttpClientTesting()
      ]
    });

    service = TestBed.inject(ProductService);
    httpMock = TestBed.inject(HttpTestingController);
  });

  afterEach(() => {
    httpMock.verify();
  });

  it('should be created', () => {
    expect(service).toBeTruthy();
  });

  it('should get all products', () => {
    const mockProducts = [
      {
        productId: 1,
        productName: 'Laptop',
        description: 'Gaming laptop',
        price: 50000,
        stock: 10,
        isActive: true,
        categoryId: 1,
        categoryName: 'Electronics'
      }
    ];

    service.getAll().subscribe(products => {
      expect(products).toEqual(mockProducts);
    });

    const request = httpMock.expectOne(apiUrl);
    expect(request.request.method).toBe('GET');
    request.flush(mockProducts);
  });

  it('should get a product by ID', () => {
    const mockProduct = {
      productId: 1,
      productName: 'Laptop',
      description: 'Gaming laptop',
      price: 50000,
      stock: 10,
      isActive: true,
      categoryId: 1,
      categoryName: 'Electronics'
    };

    service.getById(1).subscribe(product => {
      expect(product).toEqual(mockProduct);
    });

    const request = httpMock.expectOne(`${apiUrl}/1`);
    expect(request.request.method).toBe('GET');
    request.flush(mockProduct);
  });

  it('should search products with filters', () => {
    const response = {
      items: [],
      totalCount: 0,
      pageNumber: 1,
      pageSize: 10,
      totalPages: 0
    };

    service.search({
      keyword: 'laptop',
      categoryId: 1,
      minPrice: 1000,
      maxPrice: 60000,
      sortBy: 'price',
      sortOrder: 'asc',
      pageNumber: 1,
      pageSize: 10
    }).subscribe(result => {
      expect(result).toEqual(response);
    });

    const request = httpMock.expectOne(
      request => request.url === `${apiUrl}/search`
    );

    expect(request.request.method).toBe('GET');
    expect(request.request.params.get('keyword')).toBe('laptop');
    expect(request.request.params.get('categoryId')).toBe('1');
    expect(request.request.params.get('minPrice')).toBe('1000');
    expect(request.request.params.get('maxPrice')).toBe('60000');
    expect(request.request.params.get('sortBy')).toBe('price');
    expect(request.request.params.get('sortOrder')).toBe('asc');
    expect(request.request.params.get('pageNumber')).toBe('1');
    expect(request.request.params.get('pageSize')).toBe('10');

    request.flush(response);
  });

  it('should create a product', () => {
    const product = {
      productName: 'Laptop',
      description: 'Gaming laptop',
      price: 50000,
      stock: 10,
      categoryId: 1
    };

    const response = {
      productId: 1,
      ...product,
      isActive: true,
      categoryName: 'Electronics'
    };

    service.create(product).subscribe(result => {
      expect(result).toEqual(response);
    });

    const request = httpMock.expectOne(apiUrl);
    expect(request.request.method).toBe('POST');
    expect(request.request.body).toEqual(product);
    request.flush(response);
  });

  it('should update a product', () => {
    const product = {
      productName: 'Updated Laptop',
      description: 'Updated gaming laptop',
      price: 60000,
      stock: 15,
      categoryId: 1,
      isActive: false
    };

    const response = {
      productId: 1,
      ...product,
      categoryName: 'Electronics'
    };

    service.update(1, product).subscribe(result => {
      expect(result).toEqual(response);
    });

    const request = httpMock.expectOne(`${apiUrl}/1`);
    expect(request.request.method).toBe('PUT');
    expect(request.request.body).toEqual(product);
    request.flush(response);
  });
});
