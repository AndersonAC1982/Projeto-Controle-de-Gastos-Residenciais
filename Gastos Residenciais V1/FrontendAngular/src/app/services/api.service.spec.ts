import { TestBed } from '@angular/core/testing';
import { provideHttpClient } from '@angular/common/http';
import {
  HttpTestingController,
  provideHttpClientTesting,
} from '@angular/common/http/testing';
import { ApiService } from './api.service';

describe('ApiService', () => {
  let service: ApiService;
  let httpMock: HttpTestingController;

  beforeEach(() => {
    TestBed.configureTestingModule({
      providers: [ApiService, provideHttpClient(), provideHttpClientTesting()],
    });

    service = TestBed.inject(ApiService);
    httpMock = TestBed.inject(HttpTestingController);
  });

  afterEach(() => {
    httpMock.verify();
  });

  it('deve chamar GET com URL base correta', () => {
    service.get('/pessoas').subscribe();

    const req = httpMock.expectOne('http://localhost:5091/api/pessoas');
    expect(req.request.method).toBe('GET');
    req.flush([]);
  });

  it('deve chamar POST com URL base correta', () => {
    const body = { nome: 'Maria', idade: 35 };
    service.post('/pessoas', body).subscribe();

    const req = httpMock.expectOne('http://localhost:5091/api/pessoas');
    expect(req.request.method).toBe('POST');
    expect(req.request.body).toEqual(body);
    req.flush({});
  });
});
