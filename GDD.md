# Combo Tactics: Game Design Document

Jogo desenvolvido para a disciplina de Desenvolvimento de Games da UNIFESP.

## 1. Visão geral

### 1.1 Conceito

Combo Tactics é um RPG tático por turnos em pixel art no qual cada jogador monta uma equipe de três personagens e enfrenta o adversário em duelos 1 contra 1, trocando o personagem ativo ao longo da batalha. Classe e elemento decidem quem leva vantagem, e a vitória depende de montar a equipe certa, trocar na hora certa e reagir no momento exato aos golpes do adversário.

### 1.2 Ficha

| Item | Definição |
| --- | --- |
| Gênero | RPG tático por turnos, com gerenciamento de equipe |
| Plataforma | Navegador de PC, sem instalação |
| Controles | Mouse e teclado |
| Jogadores | 1 (modo História) ou 2 no mesmo computador (PvP local) |
| Público-alvo | Fãs de RPG tático, de otimização de equipes e de batalhas competitivas |
| Classificação indicativa | 14 anos |
| Modelo de negócio | Gratuito, sem anúncios e sem compras |
| Motor | Unity 6, publicado em WebGL |

## 2. História e mundo

### 2.1 Premissa

Fogo, Água e Planta eram mantidos em equilíbrio pelo Cristal Elemental, guardado no Santuário da Origem. O antigo guardião do santuário passou a acreditar que esse equilíbrio limitava o potencial dos elementos e tentou concentrar o poder deles em si. A tentativa partiu o cristal em três fragmentos: as chamas se alastraram, as águas ficaram violentas e a vegetação cresceu sem controle.

Os fragmentos foram parar em três regiões, sob a proteção de três guardiões, um de cada elemento. A energia do cristal ampliou o poder deles e distorceu suas personalidades: convencidos de que protegem o mundo, impedem qualquer um de se aproximar.

Um novo duelista parte para recuperar os fragmentos. Ao longo da jornada, descobre a história do cristal e a motivação do antigo guardião. Com os três fragmentos reunidos, chega à Fortaleza, erguida sobre as ruínas do santuário, onde o guardião o convida a se unir a ele. O duelista recusa, e a batalha final decide se o cristal volta ao santuário e o equilíbrio é restaurado, ainda que as marcas da ruptura nunca se apaguem por completo.

### 2.2 O duelista

O protagonista é um novato desconhecido que entra nos desafios por vontade própria. Ele representa o jogador, comanda a equipe e não aparece na tela nem luta: quem luta são os personagens.

## 3. Modos de jogo

### 3.1 PvP local

Dois jogadores, no mesmo computador e na mesma tela, montam suas equipes e disputam uma batalha completa, alternando os turnos. Não há divisão de tela: tudo que acontece na arena fica visível para os dois.

### 3.2 História (em desenvolvimento)

Modo para um jogador com quatro batalhas em sequência. Cada batalha só é liberada depois de vencer a anterior.

| Batalha | Adversário | Composição |
| --- | --- | --- |
| 1 a 3 | Um guardião de cada elemento | Equipe de três personagens de um único elemento, associada à região do guardião |
| 4 | Antigo guardião, na Fortaleza | Um único personagem exclusivo e muito mais forte, contra os três do jogador |

O personagem do antigo guardião pertence à classe Chefe, que não tem vantagem nem desvantagem de classe contra ninguém. No modo História, a vitória rende 100 moedas e a derrota, 50.

## 4. Personagens

### 4.1 Classes e elementos

Os nove personagens cobrem todas as combinações de três classes e três elementos.

| Classe | Perfil | Efeito da Técnica |
| --- | --- | --- |
| Guerreiro | Equilibrado e o mais rápido | Reforço de ataque: +15% de dano causado |
| Mago | Maior ataque e menor defesa | 50% de chance de aplicar o efeito negativo do seu elemento |
| Tanque | Muita vida e defesa, lento e de ataque baixo | Reforço de defesa: −15% de dano recebido |

| Elemento | Efeito negativo que aplica |
| --- | --- |
| Fogo | Chamas |
| Água | Afogamento |
| Planta | Veneno |

### 4.2 Atributos-base

| Personagem | Classe | Elemento | Vida | Ataque | Defesa | Velocidade |
| --- | --- | --- | ---: | ---: | ---: | ---: |
| Mula sem cabeça | Guerreiro | Fogo | 620 | 130 | 45 | 77 |
| Tubarão | Guerreiro | Água | 620 | 119 | 55 | 90 |
| Curupira | Guerreiro | Planta | 620 | 112 | 65 | 73 |
| Fênix | Mago | Fogo | 560 | 171 | 15 | 52 |
| Sapo Feiticeiro | Mago | Água | 560 | 160 | 25 | 65 |
| Cogumelo | Mago | Planta | 560 | 153 | 35 | 48 |
| Dragão | Tanque | Fogo | 880 | 73 | 75 | 27 |
| Poseidon | Tanque | Água | 880 | 68 | 85 | 40 |
| Árvore guerreira | Tanque | Planta | 880 | 63 | 95 | 23 |

- **Vida**: Pontos que o personagem aguenta antes de ser derrotado.
- **Ataque**: Base do dano dos golpes e dos efeitos negativos que o personagem aplica.
- **Defesa**: Cada ponto reduz em 0,5% o dano recebido.
- **Velocidade**: Define quem age primeiro na rodada, o tamanho da janela de reação e o efeito do ambiente Lua.

### 4.3 Golpes

Todo personagem tem três golpes, um de cada tipo. O efeito de cada tipo é definido pela classe e pelo elemento, descritos na seção 5.3.

| Personagem | Básico | Técnica | Especial |
| --- | --- | --- | --- |
| Mula sem cabeça | Corte Flamejante | Brado de Calor | Investida Vulcânica |
| Tubarão | Lâmina de Correnteza | Defesa Fluida | Impacto Gêiser |
| Curupira | Esmagamento com Raízes | Escudo de Madeira | Golpe Espinhoso |
| Fênix | Bola de Fogo | Chuva de Meteoros | Explosão Solar |
| Sapo Feiticeiro | Jato de Pressão | Nevasca | Prisão Gélida |
| Cogumelo | Chicote de Vinhas | Rajada de Folhas Cortantes | Esporos Tóxicos |
| Dragão | Escudo de Magma | Impacto de Cinzas | Provocação Ardente |
| Poseidon | Barreira Hidráulica | Maremoto Punitivo | Carapaça de Gelo |
| Árvore guerreira | Muralha de Troncos | Casca Grossa | Absorção Vital |

## 5. Batalha

### 5.1 Estrutura

- Cada jogador leva três personagens: um fica ativo na arena e os outros dois ficam no banco.
- Uma **rodada** termina quando os dois jogadores agem uma vez. Cada ação é o **turno** daquele jogador.
- No começo de cada rodada, o personagem ativo com maior Velocidade age primeiro. Em caso de empate, a ordem é sorteada.
- Vence quem derrotar os três personagens do adversário.

### 5.2 Ações do turno

Em seu turno, o jogador escolhe uma ação:

| Ação | Efeito |
| --- | --- |
| Golpe | Usa um dos três golpes do personagem ativo contra o ativo do adversário |
| Item | Usa um dos itens levados para a batalha (seção 6.2) |
| Trocar | Coloca um personagem do banco na arena |

Quando um personagem é derrotado, o dono escolhe quem entra no lugar dele sem gastar o turno. Se ainda não tinha agido na rodada, perde o turno dessa rodada.

### 5.3 Golpes e stamina

| Tipo | Poder | Efeito |
| --- | ---: | --- |
| Básico | 1,2 | Só dano |
| Técnica | 0,9 | Efeito da classe (seção 4.1) |
| Especial | 2,2 | Aplica o efeito negativo do elemento de quem golpeia sempre que acerta; exige stamina cheia |

A stamina é uma barra de 0 a 100 de cada jogador, não de cada personagem, e não se perde ao trocar. Ela carrega assim:

| Evento | Stamina |
| --- | ---: |
| Acertar um Básico ou uma Técnica | +20 |
| Sofrer dano de um golpe ou contra-ataque | +15 |
| Desviar, bloquear ou contra-atacar | +25 |

Usar o Especial esvazia a barra, mesmo que o adversário desvie. Itens e trocas não carregam stamina.

### 5.4 Vantagens de classe e elemento

| Ciclo | Ordem (cada um vence o seguinte) |
| --- | --- |
| Elementos | Fogo → Planta → Água → Fogo |
| Classes | Guerreiro → Mago → Tanque → Guerreiro |

As vantagens contam nos dois sentidos e se acumulam:

| Vantagens | De quem golpeia | De quem recebe |
| ---: | ---: | ---: |
| 1 | +30% de dano | −30% de dano |
| 2 | +50% de dano | −50% de dano |

A tela mostra a efetividade pelo saldo (vantagens de quem golpeia menos as de quem recebe):

| Saldo | Aviso |
| ---: | --- |
| +2 | Super efetivo! |
| +1 | Efetivo! |
| 0 | Nenhum |
| −1 | Pouco efetivo... |
| −2 | Muito pouco efetivo... |

Com uma vantagem de cada lado, o dano fica perto do normal (1,3 × 0,7 = 0,91), por isso o saldo zero não tem aviso.

### 5.5 Cálculo de dano

```
Dano = Ataque × Poder × Modificadores × (1 − 0,005 × Defesa do alvo) × Vantagens
```

- **Ataque e Defesa**: Valores com as evoluções compradas na Loja.
- **Modificadores**: Multiplicam-se entre si. Poção de Ataque ×1,3 e reforço de ataque ×1,15 de quem golpeia; Poção de Defesa ×0,7 e reforço de defesa ×0,85 de quem recebe; ambiente ×1,1 ou ×0,9 para quem golpeia.
- **Vantagens**: Multiplicadores da seção 5.4.
- **Arredondamento**: O resultado é arredondado para o inteiro mais próximo.

| Exemplo | Conta | Dano |
| --- | --- | ---: |
| Mula sem cabeça usa Básico na Fênix | 130 × 1,2 × 0,925 × 1,3 (Guerreiro vence Mago) | 188 |
| Sapo Feiticeiro usa Especial no Dragão | 160 × 2,2 × 0,625 × 1,5 (Água vence Fogo e Mago vence Tanque) | 330 |

No segundo exemplo, o Dragão também fica com Afogamento: 32 de dano por rodada durante três rodadas (seção 5.7).

### 5.6 Reação: desvio e contra-ataque

Quando um golpe é lançado, o jogador atacado tem uma janela de tempo para reagir com um clique ou com a tecla Espaço. Vale só a primeira tentativa.

- **Barra**: Um marcador atravessa a barra em 0,9 s. O ponto de impacto é sorteado a cada golpe e, em volta dele, ficam a zona azul de desvio (±0,078 s) e a zona dourada de contra-ataque (±0,030 s).
- **Desvio**: Anula o dano. No Tanque, o desvio aparece como bloqueio.
- **Contra-ataque**: Anula o dano e devolve um Básico de quem reagiu, com dano normal, que pode derrotar quem golpeou e não pode ser respondido.
- **Velocidade**: As zonas crescem ou diminuem com a diferença de Velocidade entre quem reage e quem golpeia (0,5% por ponto, de 0,85× a 1,2×).
- **Guarda do Tanque**: Depois disso, as zonas do Tanque ficam 1,3× maiores.

### 5.7 Efeitos negativos e reforços

**Efeitos negativos** (Chamas, Afogamento e Veneno):

- **Quando aplicam**: Sempre que o Especial acerta e, com 50% de chance, quando a Técnica do Mago acerta. Só aplicam se o alvo sobreviver ao golpe.
- **Dano**: 20% do Ataque de quem aplicou, no fim de cada rodada, por três rodadas. Ignora Defesa, vantagens, poções e ambiente.
- **Banco**: Continuam valendo no personagem que sai da arena e podem derrotá-lo.
- **Repetição**: Aplicar o mesmo efeito de novo renova a duração e não acumula. Um personagem pode ter os três efeitos ao mesmo tempo.
- **Remoção**: O Remédio remove todos. O personagem derrotado perde os efeitos.

**Reforços** (Técnica do Guerreiro e do Tanque):

- Valem na rodada do uso e nas duas seguintes, mesmo que o adversário desvie do golpe.
- Ficam no personagem quando ele vai para o banco. Repetir renova a duração sem acumular.

### 5.8 Ambientes da arena

A arena tem quatro ambientes. Um deles é sorteado no início da batalha, e a cada três rodadas (no começo das rodadas 4, 7, 10 e assim por diante) o ambiente muda para outro, também sorteado. A tela mostra o ambiente atual e quantas rodadas faltam para a mudança, para os jogadores planejarem as trocas.

| Ambiente | +10% de dano | −10% de dano |
| --- | --- | --- |
| Mar | Personagens de Água | Personagens de Fogo |
| Vulcão | Personagens de Fogo | Personagens de Planta |
| Floresta | Personagens de Planta | Personagens de Água |
| Lua | Velocidade abaixo de 50 | Velocidade 70 ou mais |

O modificador vale para o dano dos golpes e contra-ataques de quem golpeia, e não para os efeitos negativos.

### 5.9 Fim da batalha

- **Vitória**: Quando os três personagens de um jogador são derrotados, o outro vence.
- **Empate**: Quando os dois jogadores perdem o último personagem para os efeitos negativos no mesmo fim de rodada.
- **Abandono**: O botão Menu, com confirmação, encerra a batalha sem recompensa.

## 6. Progressão e economia

### 6.1 Perfil e moedas

O progresso é um perfil único por navegador, compartilhado pelos dois jogadores do PvP: moedas, estoque de itens e evoluções valem para os dois lados. O perfil começa com 300 moedas e é salvo automaticamente.

No PvP, toda batalha que chega ao fim (vitória ou empate) rende 100 moedas ao perfil. A recompensa do modo História está na seção 3.2.

### 6.2 Itens

| Item | Efeito | Preço |
| --- | --- | ---: |
| Kit Médico | Cura 50% da Vida máxima do personagem ativo; não pode ser usado com a Vida cheia | 40 |
| Poção de Ataque | +30% de dano causado pelo personagem ativo | 30 |
| Poção de Defesa | −30% de dano recebido pelo personagem ativo | 30 |
| Remédio | Remove Chamas, Afogamento e Veneno do personagem ativo; só pode ser usado se ele tiver algum | 30 |

- **Estoque**: Até 5 unidades de cada item no perfil.
- **Itens da batalha**: Na Seleção, cada jogador separa até 3 itens do estoque. O que um jogador separou não fica disponível para o outro.
- **Consumo**: O item só sai do estoque quando é usado. Usar um item gasta o turno.
- **Poções**: Valem na rodada do uso e nas três seguintes, ficam no personagem quando ele vai para o banco e, se repetidas, renovam a duração sem acumular.

### 6.3 Evolução de atributos

Na Loja, cada atributo de cada personagem evolui até o nível 5. Cada nível soma 3% do valor-base (no máximo +15%) e sempre pelo menos 1 ponto. As evoluções são permanentes.

| Nível | 1 | 2 | 3 | 4 | 5 |
| --- | ---: | ---: | ---: | ---: | ---: |
| Preço (moedas) | 50 | 100 | 150 | 200 | 250 |
| Bônus sobre o valor-base | +3% | +6% | +9% | +12% | +15% |

A Defesa tem teto de 100 (corte de 50% no dano), e a Loja não vende o nível que não mudaria o valor. Evoluir a Velocidade pode mudar a faixa do personagem no ambiente Lua: o Cogumelo (48) deixa de ser lento a partir do nível 2.

## 7. Interface, controles e apresentação

### 7.1 Controles

| Entrada | Uso |
| --- | --- |
| Mouse (clique) | Navegar nos menus, escolher personagens e itens, golpear, trocar, comprar na Loja |
| Clique ou Espaço | Reagir na janela de desvio e contra-ataque |

### 7.2 Telas

- **Menu**: Arte de capa em tela cheia, saldo de moedas e os botões PvP, História e Loja. O botão História fica desabilitado, com o aviso "Em breve" enquanto está em desenvolvimento.
- **Seleção**: Grade 3 × 3 com os nove personagens (linhas por classe, colunas por elemento). Cada card mostra a animação do personagem parado, nome, ícones de classe e elemento e barras de Vida, Ataque, Defesa e Velocidade, proporcionais ao maior valor do elenco. O Jogador 1 escolhe três personagens diferentes e confirma; depois o Jogador 2, que pode repetir personagens do adversário. A ordem de escolha define a ordem de entrada, e o primeiro escolhido aparece no espaço central da equipe. Depois de cada equipe vem a escolha dos itens da batalha. Um lembrete fixo mostra os ciclos de vantagem.
- **Batalha**: Os dois personagens ativos de perfil na arena, com o ambiente ao fundo. No topo, um painel por jogador com nome, ícones, Vida, stamina, efeitos negativos, poções e reforços ativos; o painel de quem joga fica dourado e uma seta marca o personagem da vez. Também mostra a rodada, o ambiente e as rodadas até a mudança. Embaixo, o menu de ações (Golpes, Itens, Trocar), com o tipo de cada golpe e a Vida dos personagens do banco. Dano e efetividade aparecem flutuando sobre o alvo, e um registro guarda o histórico da luta.
- **Resultado**: Painel sobre a arena com o vencedor (ou empate), as moedas recebidas e os botões Revanche, Trocar Personagens e Menu.
- **Loja**: Saldo no topo e duas abas. Itens: preço, estoque e botão de compra de cada item. Evoluções: grade dos nove personagens e, para o escolhido, nível, valor atual e preço do próximo nível de cada atributo.

### 7.3 Direção de arte

- **Estilo**: Pixel art em 2D, com câmera lateral fixa observando os dois personagens ativos.
- **Personagens**: Cada um tem animações de parado, golpe, dano, derrota e Especial.
- **Ambientes**: Um fundo para cada ambiente (Mar, Vulcão, Floresta e Lua), trocado quando o sorteio muda o ambiente.
- **Interface**: Placas de pedra com moldura de bronze e gemas nos cantos, com estados normal, destacado (ouro), pressionado e desabilitado (ferro). Os textos usam a fonte Pixelify Sans com sombra dura. Cores fixas identificam o Jogador 1 (laranja) e o Jogador 2 (azul).

### 7.4 Áudio e tom

- **Estilo**: Melodias medievais com timbres de chiptune (8 bits), animadas, leves e energéticas, no mesmo tom da pixel art.
- **Tom**: Competição eletrizante e vínculo com a equipe, com a tensão do sorteio do ambiente podendo virar a batalha. Não há horror nem sobrevivência.

**Músicas**:

| Momento | Música |
| --- | --- |
| Menu | Tema próprio |
| Seleção e Loja | Um tema compartilhado, mais leve; a música continua sem cortes entre as duas telas |
| Batalha | A música do ambiente sorteado no início (Mar, Vulcão, Floresta ou Lua); ela não muda quando o sorteio troca o ambiente |
| Resultado | Vinheta curta de vitória (ou de derrota, no empate) |
| História | Cada guardião usa a música do ambiente do seu elemento (Planta: Floresta, Água: Mar, Fogo: Vulcão), e o chefe final tem música própria (em desenvolvimento, junto com o modo) |

**Vozes**: Cada um dos nove personagens tem uma voz própria em chiptune, mais grave e lenta nos maiores (Árvore guerreira, Dragão, Poseidon) e mais aguda e rápida nos menores (Sapo Feiticeiro, Cogumelo). A voz toca em três momentos: ao entrar na arena, ao usar o Especial e ao ser derrotado. Golpe Básico, Técnica e dano não têm voz, para não cansar.

**Efeitos sonoros**:

- **Interface**: Clique nos botões, com sons próprios para confirmar e voltar; escolha de personagem na Seleção; compra de itens e evoluções na Loja; moedas recebidas no Resultado.
- **Golpes**: Um som de golpe e um de Especial para cada elemento (Fogo, Água e Planta).
- **Acerto**: Impacto normal ou impacto mais forte quando o golpe tem vantagem. O personagem derrotado toca um som de derrota junto com a voz.
- **Reação**: Sons próprios de desvio e de contra-ataque; o Básico devolvido no contra-ataque também toca o impacto.
- **Efeitos e itens**: Um som para cada efeito negativo (Chamas, Afogamento e Veneno), tocado quando o efeito é aplicado e quando causa dano no fim da rodada; sons de cura (Kit Médico), poção e Remédio.
- **Avisos**: Um som quando a vez passa para o outro jogador e outro quando a barra de stamina enche.
- **Mudança de ambiente**: Roleta de cassino, com tiques cada vez mais lentos, e uma fanfarra quando o novo ambiente aparece.

**Volume**: Controles separados para música e efeitos, começando em 60% e 80%, salvos no perfil (em desenvolvimento: falta o painel no Menu e na pausa da batalha).

**Créditos**: Todas as músicas e sons vêm de bancos livres, com licenças CC0 e CC-BY 4.0: músicas de Yubatake (JRPG Collection 1 e 2) e efeitos e vozes de SubspaceAudio (512 Sound Effects, 8-bit style), ambos do OpenGameArt.org. As vozes foram feitas a partir desses efeitos, com o tom alterado para cada personagem. Os créditos ficam no README e no jogo (em desenvolvimento: painel de créditos no Menu).

## 8. Tecnologia e plataforma

- **Motor**: Unity 6 (6000.3.28f1), com pipeline 2D (URP) e câmera Pixel Perfect em resolução de referência 640 × 360.
- **Publicação**: Build WebGL em 1280 × 720, hospedado no GitHub Pages: https://enriquecnogueira.github.io/DevGames/
- **Requisitos**: Navegador de PC com internet para carregar o jogo, teclado e mouse.
- **Salvamento**: O perfil fica guardado no armazenamento local do navegador e sobrevive ao recarregar a página.
- **Qualidade**: As regras de batalha, seleção, itens e progressão ficam separadas da interface e são cobertas por testes automatizados.
