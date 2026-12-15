# Epic Seven · Automação da Loja Secreta

Aplicativo desktop nativo para Windows (C# / WPF) feito para automatizar as renovações da **Loja Secreta** do **Epic Seven** (em português `pt-BR`), comprando automaticamente **Marca-páginas da Aliança** e **Medalhas Místicas**.

<p align="center">
  <img src="assets/preview.png" alt="Prévia do Epic Seven Loja Secreta" width="440" />
</p>

## Recursos

- **Interface moderna (Dark UI)** em C# WPF — executável único, leve e sem dependências externas.
- **OCR nativo do Windows (`pt-BR`) 100% em memória** — reconhece os itens e botões diretamente sem gravar arquivos temporários.
- **Detecção dupla (Nome + Preço exclusivo):**
  - **Marca-páginas da Aliança** (`184,000` Ouro)
  - **Medalhas Místicas** (`280,000` Ouro)
- **Diferenciação precisa de itens já comprados (`0/1` vs `1/1`)** por brilho e cor do botão `Comprar`.
- **Escolha flexível de limite:** defina o limite em **Pedras Celestes**, use atalhos rápidos (`30`, `300`, `900`, `3000`) ou ative o **Modo contínuo**.
- **Painel em tempo real:** contadores de renovações, Pedras Celestes gastas, compras realizadas, barra de progresso, registro colorido de atividade e botão de fixar no topo (`📌`).
- **Proteções de segurança:**
  - Verificação inicial de entrada; para imediatamente sem tentar novamente se detectar bloqueio do sistema/anti-cheat.
  - Parada de emergência instantânea ao segurar **`ESC`** ou clicar fora da janela do jogo.
  - Para automaticamente se detectar aviso de Ouro ou Pedras Celestes insuficientes.

## Download

Baixe o executável pronto (`EpicSeven_LojaSecreta.exe`) na aba **[Releases](../../releases)** deste repositório.

## Requisitos

- Windows 10 ou Windows 11 (64-bit)
- Pacote de idioma / OCR **Português (Brasil) `pt-BR`** instalado no Windows
- **Epic Seven** (cliente PC) configurado em **Português** e aberto na tela da **Loja Secreta**

## Como usar

1. Abra o **Epic Seven** e entre na **Loja Secreta**.
2. Execute `EpicSeven_LojaSecreta.exe` (o Windows solicitará permissão de Administrador para poder interagir com a janela elevada do jogo).
3. Escolha o limite de Pedras Celestes (ou marque **Modo contínuo**) e os itens desejados.
4. Clique em **▶ Iniciar Automação** e não mexa no mouse durante a execução.
5. Para parar a qualquer momento, segure **`ESC`** ou clique fora da janela do jogo.

## Como compilar a partir do código-fonte

Não é necessário instalar Visual Studio nem SDK externo — o compilador `csc.exe` do .NET Framework 4.x já vem no Windows:

```powershell
powershell -ExecutionPolicy Bypass -File .\build.ps1
```

O executável será gerado em `dist\EpicSeven_LojaSecreta.exe`.

## Aviso

Este projeto foi criado para fins educacionais e de conveniência pessoal. O uso de automações ou macros pode violar os Termos de Serviço do jogo — utilize por sua conta e risco.
