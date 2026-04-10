import { Injectable } from '@angular/core';
import { HttpClient } from '@angular/common/http';
import { Observable } from 'rxjs';

export interface ItemNota {
  produtoId: number;
  quantidade: number;
}

export interface NotaFiscal {
  id?: number;
  numeroNota: string;
  dataEmissao?: string;
  itens: ItemNota[];
}

@Injectable({
  providedIn: 'root'
})
export class NotaFiscalService {
  // ATENÇÃO: Troque pela porta da sua BillingAPI (ex: 5001, 5182, etc)
  private apiUrl = 'http://localhost:5182/api/notafiscal';

  constructor(private http: HttpClient) { }

  emitirNota(nota: NotaFiscal): Observable<NotaFiscal> {
    return this.http.post<NotaFiscal>(this.apiUrl, nota);
  }

  listarNotas(): Observable<NotaFiscal[]> {
    return this.http.get<NotaFiscal[]>(this.apiUrl);
  }
}