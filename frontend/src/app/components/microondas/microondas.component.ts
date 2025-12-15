import { CommonModule } from '@angular/common';
import { Component, inject, signal } from '@angular/core';
import { FormsModule } from '@angular/forms';
import { MicroondasService } from '../../services/microondas.service';

@Component({
  selector: 'app-microondas',
  standalone: true,
  imports: [CommonModule, FormsModule],
  templateUrl: './microondas.component.html',
  styleUrl: './microondas.component.scss'
})
export class MicroondasComponent {
  private microondasService = inject(MicroondasService);

  tempoExibicao = this.microondasService.tempoFormatado;
  stringExibicao = this.microondasService.stringExibicao;
  mensagem = this.microondasService.mensagemInfo;
  emFuncionamento = this.microondasService.emFuncionamento;
  emPausa = this.microondasService.emPausa;
  programaAtivo = this.microondasService.programaAtivo;
  programas = this.microondasService.programas;

  modeloTempoEntrada = '';
  modeloPotenciaEntrada = '';

  mostrarModal = signal(false);

  novoPrograma = {
    nome: '',
    alimento: '',
    tempo: 30,
    potencia: 10,
    stringAquecimento: '',
    instrucoes: ''
  };

  aoAlterarEntrada() {
    this.microondasService.atualizarEntradas(this.modeloTempoEntrada, this.modeloPotenciaEntrada);
  }

  selecionarPrograma(id: number) {
    this.microondasService.selecionarPrograma(id);
    const prog = this.programaAtivo();
    if (prog) {
      this.modeloTempoEntrada = prog.tempo.toString();
      this.modeloPotenciaEntrada = prog.potencia.toString();
    }
  }

  adicionarNumero(num: number) {
    if ((this.emFuncionamento() && !this.emPausa()) || this.programaAtivo()) return;
    this.modeloTempoEntrada += num.toString();
    this.aoAlterarEntrada();
  }

  iniciar() {
    this.microondasService.atualizarEntradas(this.modeloTempoEntrada, this.modeloPotenciaEntrada);
    this.microondasService.iniciarAquecimento();
    if (!this.mensagem().includes('Erro') && !this.programaAtivo()) {
      this.modeloTempoEntrada = '';
      this.modeloPotenciaEntrada = '';
    }
  }

  pausarCancelar() {
    this.microondasService.pausarOuCancelar();
    if (!this.emFuncionamento() && !this.emPausa()) {
      this.modeloTempoEntrada = '';
      this.modeloPotenciaEntrada = '';
    }
  }

  abrirModal() {
    if (this.emFuncionamento()) return;
    this.mostrarModal.set(true);
    
    this.novoPrograma = { nome: '', alimento: '', tempo: 30, potencia: 10, stringAquecimento: '', instrucoes: '' };
  }

  fecharModal() {
    this.mostrarModal.set(false);
  }

  salvarPrograma() {
    const { nome, alimento, tempo, potencia, stringAquecimento, instrucoes } = this.novoPrograma;

    if (!nome || !alimento || !tempo || !potencia || !stringAquecimento) {
      alert('Preencha todos os campos obrigatórios!');
      return;
    }

    if (!this.microondasService.verificarDisponibilidadeCaractere(stringAquecimento)) {
      alert(`O caractere "${stringAquecimento}" é inválido ou já está em uso.`);
      return;
    }

    try {
      this.microondasService.adicionarProgramaCustomizado({
        nome: nome, alimento: alimento, tempo: tempo, potencia: potencia, stringAquecimento: stringAquecimento, instrucoes: instrucoes
      });
      this.fecharModal();
    } catch (e: any) {
      alert(e.message);
    }
  }
}
