import { computed, inject, Injectable, signal } from '@angular/core';
import { interval, Subscription } from 'rxjs';
import { HttpClient } from '@angular/common/http';

export interface ProgramaMicroondas {
  id: number;
  nome: string;
  alimento: string;
  tempo: number;
  potencia: number;
  stringAquecimento: string;
  instrucoes?: string;
  customizado?: boolean;
}

export interface EstadoMicroondas {
  emFuncionamento: boolean;
  emPausa: boolean;
  tempoRestante: number;
  potencia: number;
  entradaTempoStr: string;
  entradaPotenciaStr: string;
  stringProgresso: string;
  mensagemInfo: string;
  programaAtivo: ProgramaMicroondas | null;
  listaProgramas: ProgramaMicroondas[];
}

import { environment } from '../../environments/environment';

@Injectable({
  providedIn: 'root'
})
export class MicroondasService {
  private http = inject(HttpClient);
  private apiUrl = environment.apiUrl;

  private estado = signal<EstadoMicroondas>({
    emFuncionamento: false,
    emPausa: false,
    tempoRestante: 0,
    potencia: 10,
    entradaTempoStr: '',
    entradaPotenciaStr: '',
    stringProgresso: '',
    mensagemInfo: '',
    programaAtivo: null,
    listaProgramas: []
  });

  readonly emFuncionamento = computed(() => this.estado().emFuncionamento);
  readonly emPausa = computed(() => this.estado().emPausa);
  readonly stringExibicao = computed(() => this.estado().stringProgresso);
  readonly mensagemInfo = computed(() => this.estado().mensagemInfo);
  readonly programaAtivo = computed(() => this.estado().programaAtivo);
  readonly programas = computed(() => this.estado().listaProgramas);

  readonly tempoFormatado = computed(() => {
    const tempo = this.estado().tempoRestante;
    const s = this.estado();
    if (tempo === 0 && !s.emFuncionamento && !s.emPausa && s.entradaTempoStr && !s.programaAtivo) {
      return s.entradaTempoStr;
    }
    if (tempo >= 60) {
      const minutos = Math.floor(tempo / 60);
      const segundos = tempo % 60;
      return `${minutos}:${segundos.toString().padStart(2, '0')}`;
    }
    return tempo.toString();
  });

  private timerSubscription?: Subscription;

  constructor() {
    this.carregarProgramas();
  }

  carregarProgramas() {
    this.http.get<ProgramaMicroondas[]>(`${this.apiUrl}/programas`)
      .subscribe({
        next: (dados) => {
          this.estado.update(s => ({ ...s, listaProgramas: dados }));
        },
        error: (erro) => console.error('Erro ao carregar programas', erro)
      });
  }

  verificarDisponibilidadeCaractere(char: string): boolean {
    if (!char || char === '.') return false;
    const existe = this.estado().listaProgramas.some(p => p.stringAquecimento === char);
    return !existe;
  }

  adicionarProgramaCustomizado(novoPrograma: any) {
    const comando = {
      nome: novoPrograma.nome,
      alimento: novoPrograma.alimento,
      tempo: novoPrograma.tempo,
      potencia: novoPrograma.potencia,
      stringAquecimento: novoPrograma.stringAquecimento,
      instrucoes: novoPrograma.instrucoes
    };

    this.http.post(`${this.apiUrl}/programas`, comando)
      .subscribe({
        next: () => {
          this.estado.update(s => ({
            ...s,
            mensagemInfo: `Programa '${comando.nome}' cadastrado!`
          }));
          this.carregarProgramas();
          this.limparMensagemAposDelay(3000);
        },
        error: (erro) => {
          const msg = erro.error?.error || erro.error?.message || 'Erro ao cadastrar';
          this.estado.update(s => ({ ...s, mensagemInfo: msg }));
          this.limparMensagemAposDelay(4000);
        }
      });
  }

  atualizarEntradas(tempo: string, potencia: string) {
    if (this.estado().programaAtivo) return;
    this.estado.update(s => ({ ...s, entradaTempoStr: tempo, entradaPotenciaStr: potencia }));
  }

  selecionarPrograma(programaId: number) {
    if (this.estado().emFuncionamento || this.estado().emPausa) return;

    const programa = this.estado().listaProgramas.find(p => p.id === programaId);
    if (programa) {
      this.estado.update(s => ({
        ...s,
        programaAtivo: programa,
        entradaTempoStr: programa.tempo.toString(),
        entradaPotenciaStr: programa.potencia.toString(),
        tempoRestante: programa.tempo,
        potencia: programa.potencia,
        mensagemInfo: `Programa: ${programa.nome}`
      }));
    }
  }

  iniciarAquecimento() {
    const estadoAtual = this.estado();

    if (estadoAtual.emFuncionamento && !estadoAtual.emPausa) {
      this.adicionarTempo(30);
      return;
    }

    if (estadoAtual.emPausa) {
      this.retomar();
      return;
    }

    const comando = {
      tempo: estadoAtual.programaAtivo ? null : (parseInt(estadoAtual.entradaTempoStr || '0', 10) || null),
      potencia: estadoAtual.programaAtivo ? null : (parseInt(estadoAtual.entradaPotenciaStr || '10', 10) || null),
      programaId: estadoAtual.programaAtivo?.id || null
    };

    this.http.post(`${this.apiUrl}/aquecimento/iniciar`, comando)
      .subscribe({
        next: () => {
          let tempoDefinir = comando.tempo || 30;
          let potenciaDefinir = comando.potencia || 10;

          if (estadoAtual.programaAtivo) {
            tempoDefinir = estadoAtual.programaAtivo.tempo;
            potenciaDefinir = estadoAtual.programaAtivo.potencia;
          }

          this.estado.update(s => ({
            ...s,
            emFuncionamento: true,
            emPausa: false,
            tempoRestante: tempoDefinir,
            potencia: potenciaDefinir,
            stringProgresso: '',
            mensagemInfo: s.programaAtivo ? `Preparando ${s.programaAtivo.alimento}...` : 'Aquecendo...',
            entradaTempoStr: '',
            entradaPotenciaStr: (!comando.potencia && !s.programaAtivo) ? '10' : s.entradaPotenciaStr
          }));

          this.iniciarTimer();
        },
        error: (erro) => {
          const msg = erro.error?.error || erro.error?.message || 'Erro ao iniciar';
          this.definirMensagem(msg);
        }
      });
  }

  private iniciarTimer() {
    this.timerSubscription?.unsubscribe();
    this.timerSubscription = interval(1000).subscribe(() => {
      this.estado.update(s => {
        if (s.tempoRestante <= 1) {
          this.pararAquecimento(true);
          return s;
        }
        const char = s.programaAtivo ? s.programaAtivo.stringAquecimento : '.';
        const padrao = char.repeat(s.potencia);
        const novaString = s.stringProgresso + padrao + ' ';
        return { ...s, tempoRestante: s.tempoRestante - 1, stringProgresso: novaString };
      });
    });
  }

  pausarOuCancelar() {
    const s = this.estado();
    if (s.emFuncionamento && !s.emPausa) {
      this.timerSubscription?.unsubscribe();
      this.estado.update(val => ({ ...val, emPausa: true, mensagemInfo: 'Pausado' }));
      return;
    }
    if (s.emPausa) {
      this.reiniciar();
      this.definirMensagem('Aquecimento cancelado');
      return;
    }
    this.reiniciar();
    this.definirMensagem('Programação limpa');
  }

  private retomar() {
    this.estado.update(s => ({ ...s, emPausa: false, emFuncionamento: true }));
    this.iniciarTimer();
  }

  private adicionarTempo(segundos: number) {
    const s = this.estado();
    if (s.programaAtivo) {
      this.definirMensagem('Não permitido adicionar tempo neste programa.');
      return;
    }
    const novoTempo = s.tempoRestante + segundos;
    if (novoTempo > 120) {
      this.definirMensagem('Tempo máximo excedido (2 min)');
      this.estado.update(val => ({ ...val, tempoRestante: 120 }));
    } else {
      this.estado.update(val => ({ ...val, tempoRestante: novoTempo }));
    }
  }

  private pararAquecimento(finalizado: boolean) {
    this.timerSubscription?.unsubscribe();
    this.estado.update(s => ({
      ...s,
      emFuncionamento: false,
      emPausa: false,
      tempoRestante: 0,
      stringProgresso: finalizado ? s.stringProgresso + ' Aquecimento concluído' : s.stringProgresso,
      mensagemInfo: finalizado ? 'Pronto!' : ''
    }));
  }

  private reiniciar() {
    this.timerSubscription?.unsubscribe();
    this.estado.set({
      emFuncionamento: false,
      emPausa: false,
      tempoRestante: 0,
      potencia: 10,
      entradaTempoStr: '',
      entradaPotenciaStr: '',
      stringProgresso: '',
      mensagemInfo: '',
      programaAtivo: null,
      listaProgramas: this.estado().listaProgramas
    });
  }

  private definirMensagem(msg: string) {
    this.estado.update(s => ({ ...s, mensagemInfo: msg }));
    this.limparMensagemAposDelay(4000);
  }

  private limparMensagemAposDelay(ms: number) {
    setTimeout(() => {
      this.estado.update(s => s.mensagemInfo !== '' ? { ...s, mensagemInfo: '' } : s);
    }, ms);
  }
}
