import { Injectable } from '@angular/core';
import { HttpClient } from '@angular/common/http';
import { Observable } from 'rxjs';

// Definimos como é o "molde" do produto no frontend
export interface Produto {
  id?: number;
  descricao: string;
  saldo: number;
}

@Injectable({
  providedIn: 'root'
})
export class ProdutoService {
  // ATENÇÃO: Troque o 5182 pela porta exata que aparece no seu terminal do C#
  private apiUrl = 'http://localhost:5197/api/produtos';

  constructor(private http: HttpClient) { }

  // Busca a lista de produtos (Uso do RxJS)
  getProdutos(): Observable<Produto[]> {
    return this.http.get<Produto[]>(this.apiUrl);
  }

  // Envia um novo produto para o backend
  cadastrarProduto(produto: Produto): Observable<Produto> {
    return this.http.post<Produto>(this.apiUrl, produto);
  }
}