# 🎮 SharpPSX

Emulador experimental de Sony PlayStation (PS1) desenvolvido em C# com foco em emulação de hardware, debugging e estudo da arquitetura do console.

---

# 📌 Sobre o Projeto

O **SharpPSX** é um projeto voltado para emulação do primeiro PlayStation da Sony, implementando diversos componentes internos do console para fins de aprendizado, pesquisa e compatibilidade.

O projeto foi desenvolvido utilizando tecnologias modernas do ecossistema .NET e possui ferramentas para análise do funcionamento interno do hardware do PS1.

Principais recursos:

* 🎮 Emulação de jogos de PlayStation 1
* 🧠 Emulação da CPU MIPS R3000A
* 🖥️ GPU do PlayStation
* 🔊 Sistema SPU de áudio
* 💾 Leitura de BIOS e discos
* 🔍 Ferramentas de debug
* 📜 Visualização de instruções
* 🎨 Renderização gráfica
* ⚙️ Gerenciamento de memória e barramentos

---

# 🛠️ Tecnologias Utilizadas

## Linguagem

* C#

## Framework

* .NET 6
* Windows Forms

## APIs e Bibliotecas

* SharpDX
* NAudio
* OpenGL / DirectX

---

# 📂 Estrutura do Projeto

```bash
SharpPSX/
├── cpu/
├── gpu/
├── spu/
├── memory/
├── bios/
├── renderer/
├── debugger/
├── forms/
├── Program.cs
├── MainForm.cs
└── SharpPSX.sln
```

---

# 🎮 Recursos Principais

## 🧠 Emulação da CPU

Implementação baseada na arquitetura:

* MIPS R3000A

Recursos:

* Decodificação de instruções
* Pipeline de execução
* Addressing modes
* Operações aritméticas
* Controle de interrupções
* Execução de BIOS

---

## 🖥️ GPU do PlayStation

Recursos gráficos:

* Renderização 2D
* Renderização 3D
* Sprites
* Polígonos
* VRAM handling
* Texture mapping
* Controle de resolução
* Framebuffer rendering

---

## 🔊 Sistema de Áudio (SPU)

Funcionalidades:

* Reprodução de áudio
* Processamento de canais
* Efeitos sonoros
* Streaming de áudio
* Compatibilidade SPU

---

## 💾 Sistema de Disco e BIOS

Compatibilidade com:

* BIOS do PlayStation
* Leitura de ISOs
* CD-ROM virtual
* Sistemas de arquivos do PS1

Formatos suportados:

```bash
.bin
.iso
.img
.cue
```

---

# 🔍 Ferramentas de Debug

O projeto inclui ferramentas para análise interna:

## 📜 Code Viewer

* Visualização de instruções
* Trace da CPU
* Breakpoints
* Step-by-step
* Debug em tempo real

## 📊 Memory Viewer

* Visualização de RAM
* Monitoramento de memória
* Análise hexadecimal
* Dump de memória

## 🎨 GPU Viewer

* Visualização de VRAM
* Texturas
* Paletas
* Framebuffers

---

# ⚙️ Sistema de Renderização

O SharpPSX possui:

* Renderização acelerada por hardware
* Compatibilidade DirectX/OpenGL
* Processamento de polígonos
* Controle de sincronização
* Gerenciamento de frame timing

---

# ▶️ Como Executar

## Pré-requisitos

* Windows 10 ou superior
* .NET 6 SDK
* Visual Studio 2022

---

## 🔧 Compilação

Clone o repositório:

```bash
git clone https://github.com/seu-usuario/SharpPSX.git
```

Abra o projeto no Visual Studio.

Compile em:

```bash
Release
```

ou

```bash
Debug
```

---

# 🚀 Executando

Após compilar:

1. Abra o executável
2. Configure a BIOS
3. Selecione a ISO ou jogo
4. Configure vídeo e áudio
5. Execute o jogo

---

# 📦 Dependências

O projeto utiliza bibliotecas como:

```bash
SharpDX
NAudio
System.Drawing
```

---

# 🎮 Compatibilidade

Compatível com:

* Windows x64
* .NET 6
* BIOS de PlayStation 1

---

# 📸 Interface

O projeto possui:

* Janela principal
* Debugger integrado
* Viewer de registradores
* Visualizador de memória
* Ferramentas gráficas
* Monitor de execução
* Interface de configuração

---

# 🎯 Objetivos do Projeto

O SharpPSX foi criado para:

* Estudo da arquitetura do PlayStation
* Pesquisa em emulação
* Engenharia reversa
* Desenvolvimento de ferramentas de debug
* Preservação de hardware clássico
* Aprendizado de programação de baixo nível

---

# 🚀 Melhorias Futuras

* Compatibilidade ampliada
* Save states
* Shader support
* Melhor sincronização de áudio
* Otimizações gráficas
* Vulkan renderer
* Netplay
* Sistema de plugins
* Interface modernizada

---

# 🤝 Contribuição

Contribuições são bem-vindas.

## Fluxo recomendado

```bash
# Fork do projeto

# Criar branch

git checkout -b feature/minha-feature

# Commit

git commit -m "feat: nova funcionalidade"

# Push

git push origin feature/minha-feature
```

---

# 📝 Licença

Este projeto está licenciado sob a licença MIT.

Consulte o arquivo:

```bash
LICENSE
```

---

# 👨‍💻 Autor

Desenvolvido por **Fabricio Perrone**.

---

# ⭐ Considerações Finais

O SharpPSX é um projeto avançado de emulação do PlayStation 1 focado em fidelidade técnica, aprendizado de hardware e desenvolvimento de ferramentas de debugging.

Se este projeto ajudou você ou foi útil para aprendizado, considere deixar uma ⭐ no repositório.
