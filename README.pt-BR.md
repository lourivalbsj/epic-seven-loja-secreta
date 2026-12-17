# Epic Seven · Automação da Loja Secreta

> 🇧🇷 **Português (PT-BR)** | 🇺🇸 [Read in English](README.md)

Aplicativo desktop nativo para Windows (**C# / WPF**) que automatiza as renovações da **Loja Secreta** do **Epic Seven** (Cliente PC) e compra automaticamente **Marca-páginas da Aliança** e **Medalhas Místicas** — compatível com o jogo tanto em **Português (`PT-BR`)** quanto em **Inglês (`EN`)**.

<p align="center">
  <img src="assets/preview-pt.png" alt="Prévia do Epic Seven Loja Secreta (PT-BR)" width="440" />
</p>

## Recursos

- **Interface Bilíngue (`PT` / `EN`) + Detecção Automática do Idioma do Jogo:** alterne o idioma da interface com 1 clique; o motor detecta automaticamente se o Epic Seven está em Português (`Loja Secreta`) ou Inglês (`Secret Shop`).
- **Executável Único e Moderno (Dark UI):** aplicativo C# WPF sem dependências externas ou instaladores.
- **OCR Nativo do Windows 100% em Memória:** usa o WinRT OCR (`pt-BR` / `en-US`) direto na memória, sem gravar arquivos temporários.
- **Proteção Rigorosa Contra Compras Indevidas:**
  - Nunca compra apenas pelo preço (pois equipamentos de nível 55/70 também podem custar `280,000` de Ouro).
  - Exige **nome exato + preço exato** (`184,000` para Marca-páginas da Aliança, `280,000` para Medalhas Místicas) ou **categoria `Evocação` + preço exato**.
  - Valida o conteúdo do popup de confirmação antes de comprar e clica automaticamente em **`Cancelar`** se detectar qualquer texto de Equipamento/Herói.
  - Diferencia com precisão botões ativos (`1/1`) de itens já comprados (`0/1`).
- **Controle Total:** escolha o limite em **Pedras Celestes**, use os atalhos (`30`, `300`, `900`, `3000`) ou ative o **Modo contínuo**.
- **Painel em Tempo Real:** contadores de Renovações, Pedras Celestes gastas, Marca-páginas (`+5 un.`), Medalhas Místicas (`+50 un.`), barra de progresso, registro colorido de atividade e botão **Sempre no topo (`📌`)**.
- **Segurança:**
  - Teste inicial de entrada sem repetição caso detecte bloqueio (STOVE Shield).
  - Parada instantânea segurando **`ESC`** ou clicando fora da janela do jogo.
  - Para automaticamente se detectar Ouro ou Pedras Celestes insuficientes.

## Download

Baixe o executável pronto (`EpicSeven_LojaSecreta.exe`) na aba **[Releases](../../releases)**.

## Requisitos

- Windows 10 ou Windows 11 (64-bit)
- Pacote de idioma / OCR do Windows correspondente ao idioma do jogo (`Português (Brasil)` ou `English (United States)`)
- **Epic Seven** (cliente PC) em **Português** ou **Inglês**, aberto na tela da **Loja Secreta**

## Como usar

1. Abra o **Epic Seven** e entre na **Loja Secreta**.
2. Execute `EpicSeven_LojaSecreta.exe` (o Windows solicitará permissão de Administrador para interagir com a janela elevada do jogo).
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
