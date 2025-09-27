## SharpPSX - um emulador PS1 leve totalmente desenvolvido em C# 

## Principais Características
- **Salvar Estados**: Salve e carregue o progresso do jogo a qualquer momento.
- **PGXP**: suportado por back-ends de software e hardware, com todos os ajustes entrando em vigor instantaneamente sem exigir um reinício.
- **Suporte a vários renderizadores**: alterne dinamicamente entre os renderizadores D2D, D3D, OpenGL e Vulkan para se adaptar a diferentes configurações de hardware.
- **Dimensionamento de resolução**: o back-end de Hardware suporta até 4K de saída de resolução nativa, enquanto o back-end de software melhora os visuais através do dimensionamento XBR e JINC.
- **Ferramentas de memória**: edição de memória e funcionalidade de pesquisa para usuários avançados para modificar o comportamento do jogo.
- **Suporte a Truques**: habilite códigos de truques para desbloquear conteúdo oculto ou ajustar a dificuldade do jogo.
- **Multijogador Online**: suporta jogabilidade em rede para reviver experiências de jogo clássicas.
- **Save Management**: gerencie facilmente vários arquivos salvos.

## Visão Geral Do Desempenho

/ Modo De Renderização / Uso De Memória / Hardware Recomendado / Modo Back-End |
|----------------|--------------|----------------------|-----------------------|
/ D2D | ~32 MB / máquinas mais antigas |Software / 
/ D3D / ~ 52 MB | dispositivos mais antigos |Software / 
| OpenGL / ~86 MB / ~ 138 MB | dispositivos modernos | Software / OpenGL |
/ Vulkan / ~120 MB / ~143 MB / dispositivos modernos / Software / Vulkan |

** O PGXP é suportado em back-ends de software, OpenGL e Vulkan; sistemas mais antigos devem habilitá-lo com cautela.**
> * * Teste de desempenho suave**: funciona a 60 qps num Intel Celeron i3 3215U. * sem gamedb, sem reshade.*

> * * Hardware Backend**: melhor qualidade gráfica nativa, menor uso da CPU  
> OpenGL requer uma GPU compatível com OpenGL 3.3+  
> Vulkan requer uma GPU compatível com Vulkan 1.1+

### Como utilizar o

#### 1. Configuração do BIOS valuetech
> * * Nota**: Devido a restrições legais, o emulador não inclui ficheiros BIOS. Por favor, obtenha um arquivo BIOS legal.
- Extrair o ficheiro BIOS (por exemplo, ' SCPH1001.BIN') a partir da sua consola PlayStation.
- Coloque o ficheiro na pasta` bios ' do emulador:
/ SharpPSX<br>
BIOS / < br>
Constantine 
scph1001.bin<br>
Saves / < br>
Valuetech.exe<br>

#### 2. Utilização Do ReShade
- ReShade está disponível nos modos de renderização OpenGL e Vulkan.
- >Para D3D, o ReShade tem de ser instalado separadamente.
- Prima * * Home * * para abrir a interface de definições do ReShade.
- Carregar ficheiros de sombreador pré-configurados (estão disponíveis várias predefinições).

#### 3. Jogos Multi-Discos
- **Cartão de memória 1**: cada disco utiliza o seu próprio cartão de memória.
- **Cartão de memória 2**: partilhado em todos os discos, recomendado para jogos com vários discos.

#### 4. Definições Do Controlador Extraterritorial
- As definições do teclado podem ser configuradas no menu Ficheiro.
- Os controladores são plug-and-play, sem necessidade de configuração adicional.

## Perguntas Frequentes

### Q: Por que não posso começar o jogo?
A: assegurar o seguinte:
1. O arquivo BIOS está configurado corretamente.
2. O formato do ficheiro de imagem do jogo está correcto (por exemplo,`.bin/.cue','.img/.cue', ou'.iso`).

### P: Quais jogos são suportados pelo emulador?
R: os jogos mais comuns são suportados.

### P: O Que devo fazer se o uso da CPU for muito alto?
R: Se o uso da CPU for Alto, tente usar o renderizador D2D ou reduza a resolução interna.

### P: Como posso melhorar a qualidade gráfica nativa?
R: pressione F11 várias vezes e use a tecla Home para selecionar ReShade para gráficos aprimorados.

### Q: Como faço para corrigir problemas de dessincronização de áudio?
R: tente ajustar o tamanho do buffer de áudio ou mudar o dispositivo de saída de áudio.

### P: ele suporta todas as versões da região PS1?
R: Sim, suporta os formatos NTSC-J, NTSC-U e PAL.

### Q: Por que o controlador não está vibrando?
R: para jogos que suportam feedback de vibração, você precisa pressionar * * F10 * * para alternar para * * modo analógico**

### P: Por Que o Vulkan usa mais memória?
R: porque requer memória extra para armazenar:
- 3 buffers de comando fora de ordem
- 5 protocolos de sincronização não assinados
- 11 piadas camada de validação
- Amostras de cabelo preciosas do desenvolvedor

### P: o suporte multiplataforma está disponível?
R: atualmente, apenas o Windows é suportado. Os planos futuros incluem Suporte Para Linux / macOS via.net MAUI ou Avalonia.

## Como construir
1. O projecto baseia-se no.NET 8.0 framework.
2. As declarações SDL estão incluídas no código. A DLL SDL2 ja vem inclusa no diretorio de compilação.
3. Para OpenGL, instale o OpenGL.NET pacote NuGet (. net 4.7 framework, pode ter problemas de compatibilidade) ou adicionar manualmente dependências usando OpenGL.dll (. net 8.0 compilado).
4. Para Vulkan, use o pacote vk NuGet ou adicione manualmente dependências usando vk.dll.
5. Se estiver usando uma estrutura abaixo do. NET 8.0, modifique o arquivo de projeto manualmente.
6. Alguns códigos principais são baseados em https://github.com/BluestormDNA/ProjectPSX.

## Como contribuir
Congratulamo-nos com contribuições para o SharpPSX, incluindo envios de código, relatórios de problemas ou melhorias na documentação. Veja como você pode participar:
- **Apresentar questões**: Comunicar problemas ou sugestões sobre as [questões] envie um email para fabriciodesenvolvedordeti@gmail.com
- **Enviar PRs**: bifurcar o projeto e enviar Pull Requests.

### Isenção De Responsabilidade
O SharpPSX é um projecto de código aberto destinado exclusivamente a fins de aprendizagem e investigação. Certifique-se de ter ROMs de jogos legais e arquivos BIOS e cumpra as leis e regulamentos relevantes.
< / detalhes>
