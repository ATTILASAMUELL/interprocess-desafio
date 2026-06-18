import { Injectable, signal } from '@angular/core';

export interface DialogState {
  visible: boolean;
  title: string;
  message: string;
  confirmLabel: string;
  resolve: ((confirmed: boolean) => void) | null;
}

@Injectable({ providedIn: 'root' })
export class DialogService {
  readonly state = signal<DialogState>({
    visible: false,
    title: '',
    message: '',
    confirmLabel: 'Confirmar',
    resolve: null
  });

  open(title: string, message: string, confirmLabel = 'Confirmar'): Promise<boolean> {
    return new Promise(resolve => {
      this.state.set({ visible: true, title, message, confirmLabel, resolve });
    });
  }

  confirm(): void {
    const { resolve } = this.state();
    this.close();
    resolve?.(true);
  }

  cancel(): void {
    const { resolve } = this.state();
    this.close();
    resolve?.(false);
  }

  private close(): void {
    this.state.update(s => ({ ...s, visible: false, resolve: null }));
  }
}
