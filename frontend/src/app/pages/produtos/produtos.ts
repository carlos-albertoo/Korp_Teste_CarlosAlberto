import { Component, OnInit, ChangeDetectorRef } from '@angular/core'; // Adicionado ChangeDetectorRef
import { CommonModule } from '@angular/common';
import { FormsModule } from '@angular/forms';
import { ProdutoService, Produto } from '../../services/produto'; 

// Importações do Angular Material
import { MatTableModule } from '@angular/material/table';
import { MatInputModule } from '@angular/material/input';
import { MatButtonModule } from '@angular/material/button';
import { MatFormFieldModule } from '@angular/material/form-field';
import { MatCardModule } from '@angular/material/card';

@Component({
  selector: 'app-produtos',
  standalone: true,
  imports: [
    CommonModule, FormsModule, 
    MatTableModule, MatInputModule, MatButtonModule, MatFormFieldModule, MatCardModule
  ],
  templateUrl: './produtos.html',
  styleUrl: './produtos.scss'
})
export class ProdutosComponent implements OnInit {
  produtos: Produto[] = [];
  colunasExibidas: string[] = ['id', 'descricao', 'saldo'];
  
  novoProduto: Produto = { descricao: '', saldo: 0 };

  // Injetamos o ChangeDetectorRef no construtor
  constructor(
    private produtoService: ProdutoService,
    private cd: ChangeDetectorRef 
  ) {}

  ngOnInit(): void {
    this.carregarProdutos();
  }

  carregarProdutos(): void {
    this.produtoService.getProdutos().subscribe({
      next: (dados) => {
        this.produtos = dados;
        this.cd.detectChanges(); // Força a atualização da tela
      },
      error: (err) => console.error('Erro ao carregar produtos', err)
    });
  }

  salvarProduto(): void {
    if (!this.novoProduto.descricao || this.novoProduto.saldo < 0) return;

    this.produtoService.cadastrarProduto(this.novoProduto).subscribe({
      next: (produtoCriado) => {
        // Adiciona o novo produto à lista existente
        this.produtos = [...this.produtos, produtoCriado];
        
        // Limpa os campos do formulário
        this.novoProduto = { descricao: '', saldo: 0 };
        
        // Avisa ao Angular que os dados mudaram e ele precisa redesenhar a tabela
        this.cd.detectChanges(); 
      },
      error: (err) => alert('Erro ao cadastrar: ' + err.message)
    });
  }
}