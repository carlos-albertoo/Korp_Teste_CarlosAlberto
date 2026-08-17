import { Component, OnInit, ChangeDetectorRef } from '@angular/core';
import { CommonModule } from '@angular/common';
import { FormsModule } from '@angular/forms';
import { ProdutoService, Produto } from '../../services/produto';

import { MatTableModule } from '@angular/material/table';
import { MatInputModule } from '@angular/material/input';
import { MatButtonModule } from '@angular/material/button';
import { MatFormFieldModule } from '@angular/material/form-field';
import { MatCardModule } from '@angular/material/card';

@Component({
  selector: 'app-produtos',
  standalone: true,
  imports: [
    CommonModule,
    FormsModule,
    MatTableModule,
    MatInputModule,
    MatButtonModule,
    MatFormFieldModule,
    MatCardModule,
  ],
  templateUrl: './produtos.html',
  styleUrl: './produtos.scss',
})
export class ProdutosComponent implements OnInit {
  produtos: Produto[] = [];
  produtosOriginal: Produto[] = [];
  produtosPaginados: Produto[] = [];
  colunasExibidas: string[] = ['id', 'descricao', 'saldo', 'acoes'];

  novoProduto: Produto = { descricao: '', saldo: 0 };
  termoBusca = '';
  modoEdicao = false;
  produtoEditandoId: number | null = null;
  modalAberta = false;
  quantidadeAlteracao: Record<number, number> = {};

  itensPorPagina = 5;
  paginaAtual = 1;
  totalPaginas = 1;

  constructor(
    private produtoService: ProdutoService,
    private cd: ChangeDetectorRef
  ) {}

  get paginas(): number[] {
    return Array.from({ length: this.totalPaginas }, (_, index) => index + 1);
  }

  ngOnInit(): void {
    this.carregarProdutos();
  }

  atualizarPaginacao(): void {
    this.totalPaginas = Math.max(1, Math.ceil(this.produtos.length / this.itensPorPagina));

    if (this.paginaAtual > this.totalPaginas) {
      this.paginaAtual = this.totalPaginas;
    }

    const inicio = (this.paginaAtual - 1) * this.itensPorPagina;
    const fim = inicio + this.itensPorPagina;
    this.produtosPaginados = this.produtos.slice(inicio, fim);
  }

  aplicarFiltroProdutos(): void {
    const termo = this.termoBusca.trim().toLowerCase();

    this.produtos = termo
      ? this.produtosOriginal.filter((produto) => {
          const descricao = produto.descricao?.toLowerCase() ?? '';
          const codigo = String(produto.id ?? '').toLowerCase();
          return descricao.includes(termo) || codigo.includes(termo);
        })
      : [...this.produtosOriginal];

    this.paginaAtual = 1;
    this.atualizarPaginacao();
  }

  buscarProdutos(): void {
    this.aplicarFiltroProdutos();
  }

  carregarProdutos(): void {
    this.produtoService.getProdutos().subscribe({
      next: (dados) => {
        this.produtosOriginal = dados;
        this.aplicarFiltroProdutos();
        this.cd.detectChanges();
      },
      error: (err) => console.error('Erro ao carregar produtos', err),
    });
  }

  limparFormulario(): void {
    this.novoProduto = { descricao: '', saldo: 0 };
    this.modoEdicao = false;
    this.produtoEditandoId = null;
    this.modalAberta = false;
  }

  fecharModal(): void {
    this.modalAberta = false;
    this.limparFormulario();
  }

  salvarProduto(): void {
    const produto: Produto = {
      ...this.novoProduto,
      descricao: this.novoProduto.descricao.trim(),
      saldo: Number(this.novoProduto.saldo) || 0,
    };

    if (!produto.descricao) {
      alert('Informe a descrição do produto.');
      return;
    }

    if (produto.saldo < 0) {
      alert('O saldo inicial não pode ser negativo.');
      return;
    }

    if (this.modoEdicao && this.produtoEditandoId !== null) {
      this.produtoService.atualizarProduto(this.produtoEditandoId, produto).subscribe({
        next: () => {
          alert('Produto atualizado com sucesso!');

          this.carregarProdutos();
          this.limparFormulario();
        },
        error: (err) => alert('Erro ao atualizar produto: ' + (err?.message || 'Erro desconhecido')),
      });
      return;
    }

    this.produtoService.cadastrarProduto(produto).subscribe({
      next: () => {
        alert('Produto Criado Com Sucesso!');

        this.carregarProdutos();
        this.limparFormulario();
      },
      error: (err) => alert('Erro ao cadastrar: ' + (err?.message || 'Erro desconhecido')),
    });
  }

  editarProduto(produto: Produto): void {
    this.modoEdicao = true;
    this.produtoEditandoId = produto.id ?? null;
    this.modalAberta = true;
    this.novoProduto = {
      id: produto.id,
      descricao: produto.descricao,
      saldo: produto.saldo,
    };
  }

  cancelarEdicao(): void {
    this.fecharModal();
  }

  removerProduto(id?: number): void {
    if (!id) {
      return;
    }

    const confirmado = confirm('Deseja Remover este produto do Estoque?');
    if (!confirmado) {
      return;
    }

    this.produtoService.excluirProduto(id).subscribe({
      next: () => {
        alert('Produto Removido Com Sucesso!');
        
        this.carregarProdutos();
      },
      error: (err) => alert('Erro ao remover produto: ' + (err?.message || 'Erro desconhecido')),
    });
  }

  paginaAnterior(): void {
    if (this.paginaAtual > 1) {
      this.paginaAtual -= 1;
      this.atualizarPaginacao();
    }
  }

  proximaPagina(): void {
    if (this.paginaAtual < this.totalPaginas) {
      this.paginaAtual += 1;
      this.atualizarPaginacao();
    }
  }

  irParaPagina(pagina: number): void {
    if (pagina >= 1 && pagina <= this.totalPaginas) {
      this.paginaAtual = pagina;
      this.atualizarPaginacao();
    }
  }

  obterQuantidadeProduto(id?: number): number {
    if (!id) {
      return 0;
    }

    const valor = this.quantidadeAlteracao[id];
    const numero = Number(valor ?? 0);
    return Number.isFinite(numero) ? numero : 0;
  }

  alterarSaldo(id?: number, quantidade?: number): void {
    if (!id || quantidade === undefined) {
      return;
    }

    if (quantidade === 0) {
      return;
    }

    this.produtoService.ajustarSaldo(id, quantidade).subscribe({
      next: () => {
        this.quantidadeAlteracao[id] = 0;
        this.carregarProdutos();
      },
      error: (err) => alert(err?.message || 'Erro ao ajustar saldo do produto.'),
    });
  }
}