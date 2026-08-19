import { Component, OnInit, ChangeDetectorRef, Pipe, PipeTransform } from '@angular/core';
import { CommonModule } from '@angular/common';
import { FormsModule, ReactiveFormsModule, FormControl } from '@angular/forms';
import { NotaFiscalService, NotaFiscal, ItemNota } from '../../services/nota-fiscal';
import { ProdutoService, Produto } from '../../services/produto';
import { Observable } from 'rxjs';
import { map, startWith } from 'rxjs/operators';

// Angular Material
import { MatInputModule } from '@angular/material/input';
import { MatButtonModule } from '@angular/material/button';
import { MatAutocompleteModule } from '@angular/material/autocomplete';
import { MatCardModule } from '@angular/material/card';
import { MatListModule } from '@angular/material/list';

// Pipe para somar quantidades
@Pipe({
  name: 'sumQuantidades',
  standalone: true
})
export class SumQuantidadesPipe implements PipeTransform {
  transform(itens: ItemNota[] | undefined): number {
    return itens?.reduce((sum, item) => sum + item.quantidade, 0) || 0;
  }
}

@Component({
  selector: 'app-notas-fiscais',
  standalone: true,
  imports: [
    CommonModule,
    FormsModule,
    ReactiveFormsModule,
    MatInputModule,
    MatButtonModule,
    MatAutocompleteModule,
    MatCardModule,
    MatListModule,
    SumQuantidadesPipe,
  ],
  templateUrl: './notas-fiscais.html',
  styleUrl: './notas-fiscais.scss'
})
export class NotasFiscaisComponent implements OnInit {
  produtos: Produto[] = [];
  notas: NotaFiscal[] = [];
  notasFiltradas: NotaFiscal[] = [];
  numeroNota: string = '';
  estaCarregando: boolean = false;
  notaSelecionadaId?: number;
  notaSelecionadaParaImpressao?: NotaFiscal;
  termoBusca = '';
  paginaAtual = 1;
  itensPorPagina = 5;
  totalPaginas = 1;
  modalEdicaoAberto = false;
  notaEmitidaComSucesso: boolean = false;

  itensCarrinho: ItemNota[] = [];
  quantidadeSelecionada: number = 1;

  // --- Autocomplete ---
  produtoCtrl = new FormControl<string | Produto>('');
  produtosFiltrados!: Observable<Produto[]>;
  // --------------------

  constructor(
    private notaService: NotaFiscalService,
    private produtoService: ProdutoService,
    private cd: ChangeDetectorRef
  ) {}

  ngOnInit(): void {
    this.carregarProdutos();
    this.carregarNotas();
    this.gerarNumeroSequencial();

    this.produtosFiltrados = this.produtoCtrl.valueChanges.pipe(
      startWith(''),
      map(value => {
        const name = typeof value === 'string' ? value : value?.descricao;
        return name ? this._filterProdutos(name as string) : this.produtos.slice();
      }),
    );
  }

  private _filterProdutos(value: string): Produto[] {
    const filterValue = value.toLowerCase();
    return this.produtos.filter(produto => produto.descricao.toLowerCase().includes(filterValue));
  }

  displayFn(produto: Produto): string {
    return produto && produto.descricao ? produto.descricao : '';
  }

  carregarProdutos(): void {
    this.produtoService.getProdutos().subscribe(dados => {
      this.produtos = dados;
      this.cd.detectChanges();
    });
  }

  carregarNotas(): void {
    this.notaService.listarNotas().subscribe({
      next: (notas) => {
        this.notas = notas;
        this.aplicarFiltroNotas();
        this.cd.detectChanges();
      },
      error: (err) => console.error('Erro ao carregar notas', err)
    });
  }

  aplicarFiltroNotas(): void {
    const termo = this.termoBusca.trim().toLowerCase();

    this.notasFiltradas = termo
      ? this.notas.filter((nota) => {
          const numero = nota.numeroNota?.toLowerCase() ?? '';
          return numero.includes(termo);
        })
      : [...this.notas];

    this.totalPaginas = Math.max(1, Math.ceil(this.notasFiltradas.length / this.itensPorPagina));
    if (this.paginaAtual > this.totalPaginas) {
      this.paginaAtual = this.totalPaginas;
    }
  }

  get paginas(): number[] {
    return Array.from({ length: this.totalPaginas }, (_, index) => index + 1);
  }

  get notasPaginadas(): NotaFiscal[] {
    const inicio = (this.paginaAtual - 1) * this.itensPorPagina;
    const fim = inicio + this.itensPorPagina;
    return this.notasFiltradas.slice(inicio, fim);
  }

  paginaAnterior(): void {
    if (this.paginaAtual > 1) {
      this.paginaAtual -= 1;
    }
  }

  proximaPagina(): void {
    if (this.paginaAtual < this.totalPaginas) {
      this.paginaAtual += 1;
    }
  }

  irParaPagina(pagina: number): void {
    if (pagina >= 1 && pagina <= this.totalPaginas) {
      this.paginaAtual = pagina;
    }
  }

  limparBusca(): void {
    this.termoBusca = '';
    this.paginaAtual = 1;
    this.aplicarFiltroNotas();
  }

  gerarNumeroSequencial(): void {
    this.notaService.listarNotas().subscribe(notas => {
      const total = notas.length + 1;
      const anoAtual = new Date().getFullYear();
      this.numeroNota = `NF-${anoAtual}-${total.toString().padStart(4, '0')}`;
      this.cd.detectChanges();
    });
  }

  resetFormulario(): void {
    this.itensCarrinho = [];
    this.produtoCtrl.setValue('');
    this.quantidadeSelecionada = 1;
    this.notaSelecionadaId = undefined;
    this.modalEdicaoAberto = false;
    this.estaCarregando = false;
    this.notaEmitidaComSucesso = false;
    this.notaSelecionadaParaImpressao = undefined;
    this.gerarNumeroSequencial();
  }

  adicionarItem(): void {
    const selectedProduct = this.produtoCtrl.value;

    if (!selectedProduct || typeof selectedProduct === 'string' || !selectedProduct.id || this.quantidadeSelecionada <= 0) {
      alert('Selecione um produto válido da lista e informe uma quantidade.');
      return;
    }

    const produtoId = selectedProduct.id;
    const itemExistente = this.itensCarrinho.find(item => item.produtoId === produtoId);

    if (itemExistente) {
      itemExistente.quantidade += this.quantidadeSelecionada;
    } else {
      this.itensCarrinho.push({
        produtoId: produtoId,
        quantidade: this.quantidadeSelecionada
      });
    }

    this.produtoCtrl.setValue('');
    this.quantidadeSelecionada = 1;
  }

  alterarQuantidadeItem(produtoId: number): void {
    const item = this.itensCarrinho.find(i => i.produtoId === produtoId);
    if (!item) {
      return;
    }

    const valor = window.prompt('Informe a nova quantidade:', String(item.quantidade));
    if (valor === null) {
      return;
    }

    const novaQuantidade = Number(valor);

    if (!Number.isFinite(novaQuantidade) || novaQuantidade <= 0) {
      alert('Quantidade inválida. Informe um valor maior que zero.');
      return;
    }

    item.quantidade = novaQuantidade;
  }

  removerItem(produtoId: number): void {
    this.itensCarrinho = this.itensCarrinho.filter(item => item.produtoId !== produtoId);
  }

  finalizarNota(): void {
    if (!this.numeroNota || this.itensCarrinho.length === 0) {
      alert('Adicione ao menos um item.');
      return;
    }

    this.estaCarregando = true;

    const payload: NotaFiscal = {
      id: this.notaSelecionadaId,
      numeroNota: this.numeroNota,
      dataEmissao: new Date().toISOString(),
      itens: this.itensCarrinho,
    };

    const operacao = this.notaSelecionadaId !== undefined
      ? this.notaService.atualizarNota(this.notaSelecionadaId, payload)
      : this.notaService.emitirNota(payload);

    operacao.subscribe({
      // 1. ADICIONAMOS A VARIÁVEL 'notaSalva' AQUI
      next: (notaSalva: any) => {
        const isEdicao = this.notaSelecionadaId !== undefined;
        const mensagem = isEdicao
          ? 'Nota fiscal atualizada com sucesso!'
          : 'Nota Fiscal emitida e estoque atualizado!';

        // Mostrar feedback visual de sucesso apenas para emissão
        if (!isEdicao) {
          this.notaEmitidaComSucesso = true;
          this.estaCarregando = false;
          this.cd.detectChanges();
          
          // Mostrar notificação com sucesso
          alert(mensagem);
          
          // 2. CHAMAMOS A IMPRESSÃO AUTOMÁTICA AQUI
          // Passamos a nota que o C# acabou de devolver para a tela de impressão
          if (notaSalva) {
             this.imprimirNota(notaSalva);
          }
          
          // Voltar ao estado normal após a animação
          setTimeout(() => {
            this.notaEmitidaComSucesso = false;
            this.resetFormulario();
            this.carregarNotas();
            this.cd.detectChanges();
          }, 1500);
        } else {
          // Para edição, fazer o reset imediato
          alert(mensagem);
          this.estaCarregando = false;
          this.fecharModalEdicao();
          this.resetFormulario();
          this.carregarNotas();
          this.cd.detectChanges();
        }
      },
      error: (err) => {
        const mensagem = this.notaSelecionadaId !== undefined
          ? 'Erro ao atualizar nota: '
          : 'Erro ao emitir nota: ';

        alert(mensagem + (err?.error || err?.message || 'Erro desconhecido'));
        this.estaCarregando = false;
      }
    });
  }

  statusNota(status?: number | string): string {
    const valor = Number(status ?? 0);
    return valor === 1 ? 'Fechada' : 'Aberta';
  }

  imprimirNota(nota: NotaFiscal): void {
    if (!nota.id) {
      return;
    }

    this.notaSelecionadaParaImpressao = nota;
    this.cd.detectChanges();
    
    // Aguarda a renderização do template antes de imprimir
    setTimeout(() => {
      window.print();
      // Limpar após imprimir
      setTimeout(() => {
        this.notaSelecionadaParaImpressao = undefined;
        this.cd.detectChanges();
      }, 500);
    }, 100);
  }

  editarNota(nota: NotaFiscal): void {
    this.notaSelecionadaId = nota.id;
    this.numeroNota = nota.numeroNota;
    this.itensCarrinho = nota.itens ? JSON.parse(JSON.stringify(nota.itens)) : [];
    this.produtoCtrl.setValue('');
    this.quantidadeSelecionada = 1;
    this.modalEdicaoAberto = true;
  }

  fecharModalEdicao(): void {
    this.modalEdicaoAberto = false;
    this.resetFormulario();
  }

  excluirNota(id?: number): void {
    if (!id) {
      return;
    }

    const confirmado = confirm('Deseja excluir esta nota fiscal?');
    if (!confirmado) {
      return;
    }

    this.notaService.excluirNota(id).subscribe({
      next: () => {
        alert('Nota Fiscal removido com sucesso!');
        this.carregarNotas();
        if (this.notaSelecionadaId === id) {
          this.resetFormulario();
        }
      },
      error: (err) => alert('Erro ao excluir nota: ' + (err?.error || err?.message || 'Erro desconhecido'))
    });
  }

  getDescricaoProduto(id: number): string {
    return this.produtos.find(p => p.id === id)?.descricao || 'Produto';
  }
}