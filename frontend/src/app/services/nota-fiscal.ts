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
  status?: number | string;
  itens: ItemNota[];
}

@Injectable({
  providedIn: 'root'
})
export class NotaFiscalService {
  private apiUrl = 'http://localhost:5182/api/notafiscal';

  constructor(private http: HttpClient) { }

  emitirNota(nota: NotaFiscal): Observable<NotaFiscal> {
    return this.http.post<NotaFiscal>(this.apiUrl, nota);
  }

  listarNotas(): Observable<NotaFiscal[]> {
    return this.http.get<NotaFiscal[]>(this.apiUrl);
  }

  buscarNota(id: number): Observable<NotaFiscal> {
    return this.http.get<NotaFiscal>(`${this.apiUrl}/${id}`);
  }

  atualizarNota(id: number, nota: NotaFiscal): Observable<NotaFiscal> {
    return this.http.put<NotaFiscal>(`${this.apiUrl}/${id}`, nota);
  }

  excluirNota(id: number): Observable<void> {
    return this.http.delete<void>(`${this.apiUrl}/${id}`);
  }

  imprimirNota(id: number): Observable<NotaFiscal> {
    return this.http.post<NotaFiscal>(`${this.apiUrl}/${id}/imprimir`, {});
  }
}