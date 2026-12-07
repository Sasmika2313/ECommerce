
import { TestBed } from '@angular/core/testing';
import {
  HttpTestingController,
  provideHttpClientTesting
} from '@angular/common/http/testing';
import { provideHttpClient } from '@angular/common/http';

import { CategoryService } from './category.service';

describe('CategoryService', () => {
  let service: CategoryService;
  let httpMock: HttpTestingController;

  const apiUrl = 'http://localhost:5139/api/category';

  beforeEach(() => {
    TestBed.configureTestingModule({
      providers: [
        CategoryService,
        provideHttpClient(),
        provideHttpClientTesting()
      ]
    });

    service = TestBed.inject(CategoryService);
    httpMock = TestBed.inject(HttpTestingController);
  });

  afterEach(() => {
    httpMock.verify();
  });

  it('should be created', () => {
    expect(service).toBeTruthy();
  });

  it('should get all categories', () => {
    const mockCategories = [
      {
        categoryId: 1,
        categoryName: 'Electronics',
        description: 'Electronic items',
        isActive: true
      }
    ];

    service.getAll().subscribe(categories => {
      expect(categories).toEqual(mockCategories);
    });

    const request = httpMock.expectOne(apiUrl);

    expect(request.request.method).toBe('GET');

    request.flush(mockCategories);
  });

  it('should create a category', () => {
    const category = {
      categoryName: 'Books',
      description: 'Reading materials'
    };

    const response = {
      categoryId: 2,
      ...category,
      isActive: true
    };

    service.create(category).subscribe(result => {
      expect(result).toEqual(response);
    });

    const request = httpMock.expectOne(apiUrl);

    expect(request.request.method).toBe('POST');
    expect(request.request.body).toEqual(category);

    request.flush(response);
  });

  it('should update a category', () => {
    const category = {
      categoryName: 'Updated Books',
      description: 'Updated description',
      isActive: false
    };

    const response = {
      categoryId: 2,
      ...category
    };

    service.update(2, category).subscribe(result => {
      expect(result).toEqual(response);
    });

    const request = httpMock.expectOne(`${apiUrl}/2`);

    expect(request.request.method).toBe('PUT');
    expect(request.request.body).toEqual(category);

    request.flush(response);
  });
});
