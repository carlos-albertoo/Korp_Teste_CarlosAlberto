import { Component, OnInit, ChangeDetectorRef } from '@angular/core';
import { CommonModule } from '@angular/common';
import { FormsModule } from '@angular/forms';
import { NotaFiscalService, NotaFiscal, ItemNota } from '../../services/nota-fiscal';
import { ProdutoService, Produto } from '../../services/produto';

// Angular Material
import { MatInputModule } from '@angular/material/input';
import { MatButtonModule } from '@angular/material/button';
import { MatSelectModule } from '@angular/material/select';
import { MatCardModule } from '@angular/material/card';
import { MatListModule } from '@angular/material/list';

@Component({
  selector: 'app-notas-fiscais',
  standalone: true,
  imports: [CommonModule, FormsModule, MatInputModule, MatButtonModule, MatSelectModule, MatCardModule, MatListModule],
  templateUrl: './notas-fiscais.html',
  styleUrl: './notas-fiscais.scss'
})
export class NotasFiscaisComponent implements OnInit {
  produtos: Produto[] = [];
  numeroNota: string = '';
  estaCarregando: boolean = false; // Controle do indicador de processamento
  
  itensCarrinho: ItemNota[] = [];
  produtoSelecionadoId?: number;
  quantidadeSelecionada: number = 1;

  constructor(
    private notaService: NotaFiscalService,
    private produtoService: ProdutoService,
    private cd: ChangeDetectorRef
  ) {}

  ngOnInit(): void {
    this.carregarProdutos();
    this.gerarNumeroSequencial(); // Chama logo que a tela abre
  }

  carregarProdutos(): void {
    this.produtoService.getProdutos().subscribe(dados => {
      this.produtos = dados;
      this.cd.detectChanges();
    });
  }

  // Busca quantas notas existem e cria o próximo número
  gerarNumeroSequencial(): void {
    this.notaService.listarNotas().subscribe(notas => {
      const total = notas.length + 1;
      const anoAtual = new Date().getFullYear();
      this.numeroNota = `NF-${anoAtual}-${total.toString().padStart(4, '0')}`;
      this.cd.detectChanges();
    });
  }

  adicionarItem(): void {
    if (this.produtoSelecionadoId && this.quantidadeSelecionada > 0) {
      this.itensCarrinho.push({
        produtoId: this.produtoSelecionadoId,
        quantidade: this.quantidadeSelecionada
      });
      this.produtoSelecionadoId = undefined;
      this.quantidadeSelecionada = 1;
    }
  }

  finalizarNota(): void {
    if (!this.numeroNota || this.itensCarrinho.length === 0) {
      alert("Adicione ao menos um item.");
      return;
    }

    this.estaCarregando = true; // Ativa o botão de carregando

    const novaNota: NotaFiscal = {
      numeroNota: this.numeroNota,
      itens: this.itensCarrinho
    };

    this.notaService.emitirNota(novaNota).subscribe({
      next: () => {
        alert("Nota Fiscal emitida e estoque atualizado!");
        this.itensCarrinho = [];
        this.estaCarregando = false; // Desativa o carregando
        this.gerarNumeroSequencial(); // Prepara o número para a próxima nota
        window.print(); 
      },
      error: (err) => {
        alert("Erro ao emitir nota: " + (err.error || err.message));
        this.estaCarregando = false; // Desativa o carregando se der erro
      }
    });
  }

  getDescricaoProduto(id: number): string {
    return this.produtos.find(p => p.id === id)?.descricao || 'Produto';
  }
}