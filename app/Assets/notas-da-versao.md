## 1.0.0.79 — 15/12/2026
- **Terminal em tons de cinza, como no Windows Terminal**: o texto do terminal deixa de sair com as franjas coloridas do ClearType, que afinavam o traço e o deixavam diferente do Windows Terminal.

## 1.0.0.78 — 15/12/2026
- **Terminal com as cores RGB certas**: o azul puro saía cinza, alguns azuis escuros saíam como outra cor da paleta, e um tom quase preto virava a cor padrão do texto. Vale para o texto e para o fundo, no prompt e nos programas que pintam com cores RGB.

## 1.0.0.77 — 15/12/2026
- **Terminal com o vídeo inverso certo**: o texto invertido sem cor própria (a seleção do PowerShell, a barra do `less` e do `nano`) passa a sair com o fundo na cor do texto, e o começo do prompt do oh-my-posh no tema paradox, que aparecia como um triângulo branco, sai como um recorte escuro na faixa amarela, como no Windows Terminal.

## 1.0.0.76 — 09/12/2026
- **Painel no alto da lista**: o Painel voltou para cima, e o filtro com os botões fica logo abaixo dele. Arrastar um grupo para o Painel continua levando o grupo para o nível principal.
- **Painel sem texto cortado**: o realce que aparece com o cursor sobre o Painel ficou mais alto e deixa folga em volta do nome e da contagem. Antes ele tinha a altura exata das duas linhas e parecia cortar a escrita.

## 1.0.0.75 — 09/12/2026
- **Lista de repositórios mais enxuta**: o filtro e os botões de adicionar repositório, criar grupo e obter em todos ficam numa linha só, no alto, na altura da barra de ferramentas. O nome GRepos saiu de cima da lista, porque já aparece na barra de título, e a árvore começa mais acima.
- **Rodapé alinhado**: a barra de status tem agora a altura do botão Configurações, e as duas linhas ficam na mesma altura.
- **Versão no Sobre**: a versão, a data do build e o procurar atualização saíram da barra de status e ficam em Configurações → Sobre, como no GTerm. Quando sai versão nova, o convite verde continua aparecendo na barra de status.

## 1.0.0.74 — 07/12/2026
- **Buscar no GitHub** (Ctrl+Shift+F, ou na paleta): procura **código**, **commits**, **issues** e **pull requests** em todos os repositórios de uma vez, como o "gh search". A busca fica nas contas e organizações dos repositórios da sua lista; escrevendo `repo:`, `user:` ou `org:` no texto, vale o que você escreveu. Os outros filtros do GitHub, como `path:`, `language:` e `author:`, também funcionam.
- Cada resultado mostra o que importa: no código, a linha em que a busca achou o texto; no commit, a mensagem, o autor e quando; na issue e no PR, o número, o estado e o autor. Dois cliques abrem no GitHub, e **Ir para o repositório** abre aqui mesmo o repositório do resultado, quando ele está na lista.
- A busca de código é a do GitHub: vê só a branch padrão de cada repositório e aceita até 10 buscas por minuto. Passando de 50 resultados, **Ver todos no GitHub** abre a mesma busca no site.

## 1.0.0.73 — 07/12/2026
- **Ctrl+P mostra tudo**: aberta sem nada digitado, a paleta agora lista todos os repositórios, painéis e ações. Antes ela parava nos 50 primeiros itens e, com muitos repositórios, os grupos (**Obter em …**, **Em lote: …**, os painéis) e ações como **Configurações** e **Novidades** só apareciam digitando parte do nome.

## 1.0.0.72 — 02/12/2026
- **Obter por grupo na paleta**: no Ctrl+P, **Obter em …** faz o Obter (fetch) nos repositórios de um grupo sem abrir a janela do lote. Aparece para os grupos com mais de um repositório.
- O botão **Obter** do painel do grupo fica cinza enquanto outro Obter está rodando, ou a leitura dos repositórios (ao abrir o app e no ↻ do painel), como o da barra da lista. Antes ele parecia ativo, mas o clique não fazia nada.

## 1.0.0.71 — 02/12/2026
- **Obter por grupo**: com o botão direito num grupo da lista, **Obter em …** faz o Obter (fetch) só nos repositórios daquele grupo e dos subgrupos dele. O painel do grupo ganhou o mesmo botão, **Obter**, ao lado de **Em lote…**.
- **Esperando por você sem o erro 422**: se o Windows não entregava a credencial do GitHub quando o app abria, o cartão mostrava "GitHub respondeu 422" até fechar o app. Agora ele tenta de novo depois de um minuto, ou na hora pelo ↻ do painel, e, sem a credencial, diz o motivo em vez do código.
- **Credencial do Windows indisponível**: o erro "Unable to persist credentials with the 'wincredman' credential store" agora vem explicado. O Windows abriu a sessão sem as credenciais (costuma acontecer quando ele entra sozinho depois de uma atualização), e o remédio é sair da conta do Windows e entrar de novo.
- **Status que não volta atrás**: com várias leituras ao mesmo tempo (a varredura, a recarga da aba, o Obter), a que começou antes podia chegar por último e deixar um repositório com o status antigo até a varredura seguinte. Agora vale sempre a leitura mais nova.

## 1.0.0.70 — 30/11/2026
- **Obter em todos**: o botão ao lado de "Novo grupo", no alto da lista de repositórios, agora faz o **Obter** (fetch) em todos os repositórios de uma vez. Antes ele só relia as pastas no disco, e o que chegava no remoto só aparecia depois de obter repositório por repositório. Cada repositório se atualiza na lista assim que o dele termina, e no fim o aviso diz quantos vieram, onde há commits para puxar e onde deu erro. Ele não puxa nada: os seus arquivos ficam como estão.

## 1.0.0.69 — 19/11/2026
- **Atualizar num clique só**: o ícone de atualização na barra de status agora procura a versão nova e, se houver, já pergunta se você quer atualizar. Antes ele só avisava, e era preciso clicar depois no convite ao lado. O convite e o **Procurar atualização** da paleta fazem o mesmo.
- **Preferências viraram Configurações**, no mesmo visual do GNotas e do GTerm: cada seção da lista tem o seu ícone, a escolhida aparece num cartão, e cada campo traz embaixo uma explicação do que faz. Tema, densidade, estilo da árvore e a aba que abre primeiro viraram botões lado a lado.
- **Sobre**: nova seção com a versão em uso e um botão que procura atualização. Achando uma versão nova, ele fica verde, como **Atualizar para…**, e o mesmo botão atualiza. O aviso de versão nova e o modo portátil também ficam aqui.
- **Notas da versão**: a seção mostra todas as versões, uma embaixo da outra, da mais nova para a mais antiga, sem precisar escolher uma por vez.
- As mensagens que mandavam para "Preferências → Autenticação" agora apontam para o lugar certo: **Configurações → Contas**, **→ Terminal** ou **→ Diff externo**.

## 1.0.0.68 — 17/11/2026
- **Estilo retrô nos quadros do perfil**: com o botão direito no cartão, em **Estilo dos quadros**, os quatro quadros viram displays de LEDs, como os de fliperama: **matriz de pontos** (LEDs redondos com a grade apagada atrás), **pontos flutuantes** (sem a grade) ou **OLED** (pixels quadrados). **Clássico** volta ao de antes, e a escolha fica guardada.
- No retrô, os números passam um de cada vez, cada um entrando com um efeito diferente e um brilho que corre sobre ele; o anel dos dias ativos enche ao abrir, a barra de linguagens cresce e encolhe a cada linguagem, e o ritmo semanal acende aos poucos. Parando o mouse num quadro, a dica diz todos os números de uma vez.
- A **cor de destaque** vira a cor do display: âmbar, verde, roxo, ciano, vermelho ou azul, sobre um painel escuro; **GitHub** usa as cores do tema do app.
- **Quadriculado na cor de destaque**: as casinhas das contribuições e a legenda "menos … mais" passam a seguir a cor escolhida. Na cor **GitHub** continuam verdes.

## 1.0.0.67 — 17/11/2026
- **Quadros no cartão de perfil**: embaixo do quadriculado do painel geral, quatro quadros no estilo dos cartões de perfil do GitHub. Em janela larga ficam lado a lado; mais estreita, dois a dois.
- **Resumo**: commits, pull requests, revisões e issues dos últimos 12 meses, e um anel com a parte do ano em que você teve alguma contribuição. O que o GitHub conta mas não detalha (os repositórios da organização) aparece à parte, como **Privadas**.
- **Linguagens**: a barra colorida com o percentual de cada linguagem, pelas linhas dos seus commits nos repositórios desta máquina. Para ela aparecer, use **contar** (ou o ↻ ao lado das linhas) uma vez.
- **Ritmo semanal**: o ano somado por dia da semana, com o dia mais cheio, o mais vazio e quanto cai em dias úteis.
- **Sequências**: a sequência atual de dias com contribuição, a maior, o melhor dia e o melhor mês, e o ano em barrinhas com as sequências destacadas.
- **Cor de destaque**: com o botão direito no cartão, escolha a cor das barras, do anel e das sequências: GitHub, âmbar, verde, roxo, ciano, vermelho ou azul. A escolha fica guardada.

## 1.0.0.66 — 12/11/2026
- **Enviar na branch apagada no remoto**: quando a branch é apagada no GitHub (por exemplo, ao mesclar o pull request apagando a branch) e você usa o **Obter**, a branch daqui fica sem par. O **Enviar** ficava desligado, dizendo que ela estava em dia. Agora ele liga, a dica avisa que a branch será criada no remoto, e o envio a recria lá.
- Nessa situação, o **Obter** e o **F5** dizem que a branch está sem par, em vez de "em dia com o remoto".
- O mesmo vale para o clone de um repositório vazio: depois do primeiro commit, o **Enviar** já funciona.
- No **lote**, a branch com o par apagado é pulada, com o motivo na linha. Recriar a branch fica para o **Enviar** de cada repositório.

## 1.0.0.65 — 12/11/2026
- **Puxar com o total de arquivos**: o número no botão **Puxar** também passa a ser o de arquivos, os que chegam do remoto. Lado a lado, **Puxar** e **Enviar** agora contam a mesma coisa.
- A dica do **Puxar** diz os dois números, por exemplo "Trazer 2 commits com 5 arquivos do remoto".
- Na árvore e nos cartões do painel, o **↓** continua contando commits, como o **↑**.

## 1.0.0.64 — 12/11/2026
- **Enviar com o total de arquivos**: o número no botão **Enviar** passa a ser o de arquivos que vão para o remoto. Antes era o de commits: um commit com três arquivos mostrava "1", e parecia que faltava arquivo.
- Parando o mouse no botão, a dica diz os dois números, por exemplo "Enviar 1 commit com 3 arquivos".
- Em branch que ainda não existe no remoto, o número também aparece. Antes o botão ficava sem número, mesmo com commits a enviar.
- Na árvore e nos cartões do painel, o **↑** continua contando commits.

## 1.0.0.63 — 10/11/2026
- **Branch na hora**: ao abrir o app, a branch de cada repositório já aparece na árvore e nos cartões do painel junto com o nome. Antes ela surgia aos poucos, conforme cada repositório era consultado. O que há para enviar, receber e as alterações continuam chegando logo em seguida.

## 1.0.0.62 — 10/11/2026
- **Abertura mais rápida**: com muitos repositórios, o app abre bem mais depressa. Num workspace de 61 repositórios, a janela aparece em pouco mais de 1 segundo (antes passava de 2), a tela já responde em menos de 3 segundos (antes, perto de 6) e a esteira e os pull requests de todos os cartões chegam na metade do tempo.
- A esteira de cada cartão do painel aparece assim que o status daquele repositório chega, sem esperar os outros.
- **Enviar leva ao histórico**: depois de enviar os commits pela aba **Alterações**, o app passa sozinho para o **Histórico**, onde dá para ver a branch remota alcançar a local. Se o envio falhar, você continua em Alterações.
- O executável ficou um pouco maior, porque agora já vem compilado para abrir mais rápido.
- A primeira abertura depois de uma atualização ainda pode demorar alguns segundos: é o Windows conferindo o arquivo novo. Da segunda em diante, a abertura é rápida.

## 1.0.0.61 — 09/11/2026
- **Mensagem de commit do GConv**: no repositório de um módulo convertido de DBISAM para MySQL pelo GConv, a aba **Alterações** já abre com a mensagem de commit da conversão no campo: o resumo, os pedidos e os commits da Origem, com o texto que cada desenvolvedor escreveu. As correções que o GConv fez depois entram no fim da mesma mensagem.
- Em cima do campo, uma linha diz de onde a mensagem veio, por exemplo "conversão do Notas em 09/11 10:24 + 1 correção".
- O que você digitou não é trocado, nem a mensagem do **Emendar último**. Para tirar a mensagem do GConv, apague o texto ou clique no **X** da linha. Ela não volta, a não ser que o GConv grave uma nova (uma correção, por exemplo).
- A mensagem só vale para as alterações que o GConv deixou. Depois do commit, ou ao trocar de branch, ela some do campo e não aparece mais.
- O campo de mensagem cresce até um limite e, passando dele, rola por dentro. Uma mensagem longa não empurra mais as listas de arquivos.

## 1.0.0.60 — 05/11/2026
- **Pull request criado com aviso**: depois de criar um pull request, a janela mostra uma faixa verde com o número dele e o caminho (por exemplo, de feat/x para develop), e um botão para abrir no GitHub. Antes ela só passava para o detalhe, e não ficava claro que tinha dado certo.
- **Mesclar com cuidado**: o botão **Mesclar** deixou de ser o destaque da tela. Ao mesclar um pull request que ainda não tem revisão aprovada, ou que tem um pedido de mudanças, a confirmação avisa isso numa faixa amarela antes de você confirmar.

## 1.0.0.59 — 04/11/2026
- **Diff em dia ao salvar de novo**: com um arquivo já na lista de alterações, salvar de novo agora atualiza o diff aberto na hora. Antes ele continuava mostrando a versão anterior até você trocar de aba. Vale também para o arquivo preparado.
- Salvar enquanto a tela ainda está se atualizando não se perde mais: ela se atualiza de novo em seguida.

## 1.0.0.58 — 03/11/2026
- **Cor do grupo**: na janela de grupo, as bolinhas de cor continuam na cor delas com o mouse em cima. Antes elas ficavam brancas.

## 1.0.0.57 — 03/11/2026
- **Botão desligado fica cinza**: o **Commit** sem mensagem e qualquer outro botão que não pode ser usado aparecem cinza e apagados. Antes eles mantinham a cor da ação e pareciam clicáveis.
- **Enviar só com o que enviar**: o botão liga quando há commit à frente do remoto ou quando a branch ainda não existe lá. Com a branch em dia, sem remoto ou fora de uma branch, ele fica desligado, e a dica do mouse explica o motivo.
- **Preparar, Descartar e Remover tudo** ficam desligados quando a lista está vazia ou só tem arquivos em conflito.
- **Salvar comentário** em pull requests e issues fica desligado enquanto o texto está vazio.
- **Diff do Histórico em janela estreita**: com um arquivo aberto, **Diff externo** saía cortado na borda. Quando falta espaço, ele e o **Arquivo inteiro** ficam só com o ícone, e o nome aparece na dica do mouse.

## 1.0.0.56 — 30/10/2026
- **Ícones e cores em todas as janelas**: Esteira, Pull requests, Issues, Releases, Segredos, Preferências, Painel, Conflitos, Pastas de trabalho, Terminal e os diálogos agora seguem o mesmo padrão de pílulas da janela principal. A mesma ação tem o mesmo ícone e a mesma cor em qualquer lugar: criar em verde, editar e salvar em azul, mesclar em roxo, excluir e parar em vermelho, cancelar e fechar em cinza.

## 1.0.0.55 — 30/10/2026
- **Trocar de branch com um clique**: na janela de Branches, clicar na linha já troca de branch e volta para o repositório. Arrastar uma branch sobre outra continua abrindo as opções de mesclar, rebase e pull request.
- **Excluir branch local**: pela lixeira que aparece ao passar o mouse na linha ou pelo menu do botão direito. A confirmação avisa quando a branch tem commits que não estão em nenhum outro lugar, e a branch remota nunca é apagada.
- **Novo visual em pílulas**: os botões seguem o mesmo padrão das outras ferramentas, com ícone e uma cor por tipo de ação: verde para criar e trocar, roxo para mesclar e rebase, vermelho para excluir e descartar.
- **Barra de ferramentas repaginada**: pílulas com ícone e texto; sem espaço, viram bolinhas só com o ícone. Remoto, Local, Terminal e os ajustes do diff ficam sempre como bolinhas, com o nome na dica do mouse.
- **Menus de contexto renovados**: cantos arredondados e o ícone na cor da ação em cada item. O menu de uma branch agora traz também **Trocar** e **Excluir**.

## 1.0.0.54 — 30/10/2026
- **Barra de ferramentas não derruba mais o aplicativo**: em algumas larguras da janela, inclusive a padrão, dependendo do nome da branch e do estado da Esteira, a barra ficava alternando entre cheia e compacta até o aplicativo fechar. Agora ela decide pela largura medida de verdade e não oscila.
- **Janela estreita de novo**: a largura mínima voltou para 960 px, o que permite encaixar a janela em meio monitor e usar telas menores. Na barra compacta os botões ficam mais próximos e o nome do repositório encurta antes.
- **Sidebar volta à largura escolhida**: ao estreitar a janela ela cede, e ao alargar volta ao tamanho que você deixou. Perto da largura mínima, a pílula da branch encurta para não encostar nos contadores.
- **Histórico em janela estreita**: as listas de commits e de arquivos encolhem para o diff continuar inteiro, e autor, data e hash descem para a linha de baixo quando não cabem.
- **Dica da Esteira sempre com o estado**: passando o mouse no botão aparece "Esteira cancelada", "Esteira pulada" e assim por diante, mesmo com a barra compacta.

## 1.0.0.53 — 26/10/2026
- **Esteira sem botão por cima do texto**: no tamanho com que a janela abre, o "atualiza sozinha…" ficava embaixo de **Segredos e variáveis…** e o **Fechar** saía cortado. Agora **Segredos e variáveis…** e **Abrir no GitHub** ficam no alto, ao lado do nome do repositório; o **só a branch** fica junto dos contadores da lista; e **Reexecutar**, **Só as falhas** e **Parar** ficam em cima do passo a passo da execução escolhida.
- **Barra de ferramentas compacta**: quando a janela não comporta a barra inteira, os botões ficam só com o ícone e a legenda passa para a dica do mouse. Ao alargar a janela, as legendas voltam. A branch continua com o nome à vista, e nome e pasta do repositório muito compridos encurtam com reticências.
- **Larguras mínimas**: a janela principal não estreita abaixo de 1240 px, a de pull requests abaixo de 940 e a de branches abaixo de 660. Abaixo disso, botões saíam cortados ou um por cima do outro.

## 1.0.0.52 — 22/10/2026
- **Listas de alterações redimensionáveis**: a linha entre "Preparado para commit" e "Alterações locais" agora se arrasta. Com muitos arquivos de um lado, puxe a linha para dar mais espaço a essa lista.
- **Preparar tudo, Descartar tudo e Remover tudo em pílula**, no mesmo estilo das ações do Histórico: ficam mais fáceis de achar e de clicar.

## 1.0.0.51 — 21/10/2026
- **Trocar de branch volta para o repositório**: na janela de Branches, o **Trocar** e o **Criar e trocar** fecham a janela assim que a troca dá certo, e você já cai no repositório na branch nova. Se a troca falhar, a janela continua aberta com o erro.

## 1.0.0.50 — 19/10/2026
- **Merge confirmado na tela de pull requests**: ao mesclar, aparece a mensagem de sucesso e a lista passa a mostrar os fechados e mesclados, com o PR recém-mesclado selecionado.

## 1.0.0.49 — 15/10/2026
- **Painel agrupado como a árvore**: em vez de "DBISAM / Componentes" e "DBISAM / Projetos" soltos, o painel mostra a pasta **DBISAM** com as subpastas dentro, recuadas. A contagem e o resumo de uma pasta fechada incluem o que está nas subpastas, e recolher a pasta esconde tudo o que há nela.

## 1.0.0.48 — 15/10/2026
- **Sidebar mais colorida**: os botões de adicionar repositório (verde), novo grupo (roxo) e atualizar (azul) ganharam fundo na cor da paleta, no mesmo tom das pílulas de grupo.
- **Preferências no rodapé da sidebar**, com o nome escrito, longe das ações do dia a dia.

## 1.0.0.47 — 15/10/2026
- **Log dos passos da esteira**: clique num passo para ver o log dele logo abaixo, com os erros em destaque. O botão **log** do job abre o texto inteiro no editor.
- **Artefatos**: a janela da esteira lista o que a execução gerou; **Baixar** extrai na pasta escolhida.
- **Releases**: novo botão na barra para criar, editar, publicar rascunho, excluir e anexar arquivos. Sugere a próxima tag e pode gerar as notas pelo GitHub.
- **Trazer PR para a máquina**: na janela de pull requests, busca o PR e muda para a branch dele (PR de fork vira `pr/N`).
- **Responsáveis, revisores e marco**: botão **Ajustar** nas janelas de pull requests e de issues.
- **Publicar no GitHub** e **Fazer fork**: pela paleta (Ctrl+P). Publicar cria o repositório, liga como origin e envia a branch atual.
- **Esperando por você**: cartão no painel geral com os PRs que pedem sua revisão, o que está atribuído a você e os seus PRs abertos.
- **Segredos e variáveis** do GitHub Actions: botão na janela da esteira e na paleta. O segredo é cifrado antes de sair da máquina.

## 1.0.0.46 — 15/10/2026
- **Status da esteira em dia**: com o repositório aberto, a barra mostrava "Esteira rodando" depois de a execução já ter terminado. Agora, enquanto a esteira roda, o status é consultado a cada 15 segundos e muda sozinho para "ok" ou "quebrou" quando ela termina. Depois de **Enviar**, o app também fica de olho por um minuto e meio, que é quando a execução nova costuma aparecer.
- **F5 com aviso próprio**: aparece "Verificando alterações…" e, no fim, "Alterações verificadas" com o que há para puxar e para enviar. O F5 também atualiza o status da esteira.

## 1.0.0.45 — 15/10/2026
- **Histórico se atualiza sozinho**: commit, troca de branch, tag ou fetch feitos por fora (no terminal, em outro programa) aparecem no Histórico sem precisar trocar de aba. Salvar arquivo no editor não mexe na lista, então a rolagem e o commit escolhido ficam onde estavam.
- **F5 atualiza o repositório aberto**: obtém do remoto (contadores do que há para enviar e puxar ficam em dia) e recarrega a aba visível. Funciona de qualquer lugar da janela.

## 1.0.0.44 — 13/10/2026
- **Grafo do Histórico em repositórios grandes**: com dezenas de branches abertas ao mesmo tempo, as linhas do grafo passavam por cima da mensagem dos commits. Agora o grafo fica na própria coluna.
- Quando as linhas não cabem, elas se aproximam e ficam mais finas, em vez de invadir o texto. Em repositório com poucas branches nada muda.

## 1.0.0.43 — 09/10/2026
- **Árvore em ordem alfabética**: os grupos e subgrupos aparecem por nome dentro do pai, e não mais na ordem em que foram criados. Vale também para a lista de grupos nas Preferências e para o campo **Dentro de**.
- Dentro de cada grupo, pares e repositórios avulsos seguem uma ordem só — o par entra pelo título dele. Antes os pares vinham todos primeiro.

## 1.0.0.42 — 09/10/2026
- Os avisos de sucesso, de informação e de operação em andamento aparecem na barra de ferramentas, ao lado do **Desfazer**, em vez de flutuar sobre o conteúdo. Passe o mouse para ler o texto inteiro quando ele for cortado.
- Erro continua no cartão de baixo, com a explicação completa, até ser fechado. O cartão de baixo também é usado quando não há repositório aberto ou quando a janela está estreita demais para o aviso caber na barra.

## 1.0.0.41 — 09/10/2026
- Os avisos de sucesso e de informação (Obter, Puxar, Enviar, troca de branch) somem em 3 segundos — antes ficavam 7. Erro continua na tela até ser fechado.

## 1.0.0.40 — 09/10/2026
- Busca do Histórico pelo código do commit: quando mais de um commit começa com o que foi digitado, aparecem todos no topo, do mais novo para o mais antigo — antes não aparecia nenhum.
- O código colado com **#** na frente (`#c32497c`) também acha o commit.

## 1.0.0.39 — 07/10/2026
- Histórico: botão **Markdown** mostra a mensagem do commit renderizada (título, lista, link clicável). A escolha é lembrada.
- **Copiar texto** leva a mensagem como foi escrita; **Copiar formatado** leva a renderizada, que cola com título, lista e link no Word, no Outlook e no Teams — e como texto limpo onde a formatação não chega.
- No Markdown renderizado a seleção atravessa os parágrafos: dá para arrastar pela mensagem inteira, usar Ctrl+A e Ctrl+C, ou o clique direito. Vale também para o Leia-me, as Novidades e as descrições de PR e de issue.
- Clicar numa linha com link não abre mais o navegador: só o clique em cima do próprio link, que agora aparece sublinhado.
- As ações do commit viraram botões em pílula, separados da mensagem.

## 1.0.0.38 — 07/10/2026
- **Avisos repaginados**: o cartão ganhou cor por resultado (verde deu certo, vermelho falhou, amarelo ainda está rodando, azul é informação), ícone, título e detalhe. Sucesso e informação somem sozinhos; erro fica até ser fechado.
- Obter, Puxar e Enviar dizem em português o que aconteceu: quantos commits chegaram, quantos foram enviados, ou que já estava em dia. Os erros mais comuns do git vêm explicados, com o que fazer.
- O histórico abre já no commit mais recente, com o detalhe carregado, e mantém o commit escolhido ao recarregar.
- A janela reabre como ficou da última vez: maximizada, ou no mesmo tamanho e centralizada no monitor.

## 1.0.0.37 — 07/10/2026
- **Arrastar e soltar na árvore**: arraste um repositório para cima de outro grupo para mudá-lo de grupo, ou um grupo para cima de outro para virar subgrupo dele. Soltar um grupo na linha **Painel** o leva ao nível principal. O grupo que vai receber fica destacado enquanto você arrasta.
- O cartão de perfil do painel aparece na hora, com o que foi mostrado da última vez, e se atualiza por trás. O botão **Atualizar** busca os dados novos.
- Cores: digitar o código muda a cor imediatamente, sem precisar sair do campo.

## 1.0.0.36 — 07/10/2026
- **Grupos dentro de grupos**: pasta, subpasta e repositórios, em quantos níveis quiser. Crie um subgrupo pelo clique direito no grupo, pelo campo **Dentro de** do diálogo de grupo ou pelo botão **Subgrupo** nas Preferências. O mesmo campo serve para mudar um grupo de lugar.
- O contador, o painel e o lote de um grupo passam a incluir os subgrupos. Excluir um grupo sobe os subgrupos e os repositórios dele um nível.
- **Painel de cores**: a amostra ao lado do código da cor abre uma paleta para escolher. Vale para a cor de destaque, que agora aceita qualquer cor, e para a cor de cada grupo.
- Esteira: passo que o workflow pula de propósito aparece como pulado, em vez de sem informação e com "0s".

## 1.0.0.35 — 07/10/2026
- **Issues** dentro do aplicativo: botão na barra, no cartão do painel e na paleta. Lista as abertas e as fechadas, filtra pelas etiquetas e por texto, e permite criar, editar (título, descrição e etiquetas), comentar, fechar e reabrir.
- Pull requests ganharam as abas **Conversa**, **Commits** e **Arquivos**, com os comentários e as revisões em ordem de tempo e o diff de cada arquivo.
- Na conversa do pull request dá para comentar, aprovar, pedir mudanças e editar o título e a descrição. Seus próprios comentários podem ser editados e excluídos, no PR e nas issues.
- O pull request acompanha o GitHub Actions sozinho: avisa quando está aguardando começar, quantas verificações já terminaram, o passo que está rodando e o tempo de cada uma.
- Alterações: a coluna de arquivos tem largura mínima e os botões não saem mais por cima do painel de diferenças.
- Alterações: num repositório sem pendências o painel fica vazio de verdade, sem o nome do último arquivo que tinha aparecido.

## 1.0.0.34 — 07/10/2026
- **Pull requests** dentro do aplicativo: botão **PRs** na barra e no cartão do painel. Lista os abertos com a situação das verificações, cria o da branch atual, mescla (merge, squash ou rebase) e fecha. Tudo que escreve no GitHub confirma antes.
- **Resolver conflito bloco a bloco**: botão **Resolver** no arquivo em conflito mostra o seu lado, o deles e o resultado, que pode ser editado. O arquivo é salvo no mesmo encoding e já marcado como resolvido.
- **Arrastar uma branch sobre outra**, na tela de branches e no grafo do histórico, para mesclar, fazer rebase ou abrir pull request. O clique direito na branch oferece o mesmo contra a branch atual.
- **Paleta de comandos** com Ctrl+P: digite um pedaço do nome para ir a um repositório, trocar de branch ou rodar uma ação.
- **Pastas de trabalho** (worktrees), pela tela de branches: abrir outra branch em outra pasta, sem guardar o que está em andamento.
- **Em lote**, no painel e no par Origem × Destino: obter, puxar, enviar ou trocar de branch em vários repositórios de uma vez. O puxar em lote só avança; onde há commit local ainda não enviado, o repositório fica como está e avisa.
- **Comparar** duas branches, tags ou commits: quantos commits cada lado tem a mais, os arquivos diferentes e o diff de cada um.

## 1.0.0.33 — 07/10/2026
- Esteira: filtrar por uma situação sem execuções deixa de mostrar o passo a passo da execução anterior por baixo dos avisos, e o aviso passa a dizer que não há execução naquela situação, em vez de dizer que a branch não tem nenhuma.
- Esteira: ao trocar de execução, os passos da anterior somem enquanto os novos carregam.

## 1.0.0.32 — 07/10/2026
- Terminal embutido: texto fosco aparece apagado, como nos outros terminais. A sugestão que o Claude Code oferece para completar com Tab deixa de se confundir com o que você digitou.

## 1.0.0.31 — 06/10/2026
- Com muitos repositórios o aplicativo abre sem travar: o painel aparece na hora e cada repositório mostra a branch e as pendências assim que responde, em vez de todos esperarem o último.
- **Atualizar** clicado durante a varredura automática deixa de ser ignorado, e o painel passa a acompanhar a varredura automática.
- Barra de status: o clique em procurar atualização e em baixar a versão nova pega de primeira (a dica do botão abria por cima dele).
- Procurar atualização avisa quando a consulta falha, em vez de dizer que você já está na versão mais recente.

## 1.0.0.30 — 06/10/2026
- Preferências: nova seção **Notas da versão**, com o que mudou em cada versão. Ela vem dentro do aplicativo e funciona sem internet.

## 1.0.0.29 — 06/10/2026
- Diff no desenho do GitHub: realce de sintaxe (Delphi, C#, XML, SQL, JSON e outras), coluna do `+` e `−` separada do código, número da linha alterada em destaque e faixa em cada bloco.
- Contador `+N −N` com os cinco quadrinhos no cabeçalho do arquivo e botão **Arquivo inteiro**, que mostra o arquivo todo com as alterações marcadas.
- **Diff externo**: informe nas Preferências a pasta de instalação (ou o `.exe`) da sua ferramenta — Beyond Compare, WinMerge, Meld, KDiff3, P4Merge, TortoiseGitMerge e VS Code são reconhecidos — e abra pelo botão do painel de diferenças ou pelo clique direito.
- Preferências separadas por seção, com a lista à esquerda.

## 1.0.0.28 — 06/10/2026
- **Ignorar alterações** só nesta máquina: por arquivo, pelos selecionados ou todos, sem mexer no repositório. **Ver ignorados** traz de volta.
- Arquivo novo pode ir para o `.gitignore` pelo clique direito.
- Windows 10: a barra de título passa a seguir o tema escuro.

## 1.0.0.27 — 02/10/2026
- **Enviar** funciona em branch vinculada a outra de nome diferente (feature criada a partir de `origin/develop`): cria a remota de mesmo nome e refaz o vínculo.

## 1.0.0.26 — 02/10/2026
- Alterações: seleção de vários arquivos com Ctrl/Shift para preparar ou descartar só eles, **Reverter** (voltar ao último commit ou ao remoto), commit com Ctrl+Enter e emendar já com a mensagem anterior.
- Conflitos: **Meu**, **Deles** ou resolvido por arquivo, e faixa de merge/rebase em andamento com Continuar e Abortar.
- Diff: preparar ou remover só as linhas escolhidas.
- Histórico: copiar hash, criar branch ou tag no commit, cherry-pick, reverter commit, reset (soft, mixed, hard), busca por mensagem, autor ou hash e reorganizar commits (rebase interativo sem editor).
- Desfazer a última ação, histórico do arquivo e autoria das linhas (blame).
- Opções de trazer todas as tags e de sincronizar todas as branches em Obter e Puxar.

## 1.0.0.25 — 02/10/2026
- Consultas ao GitHub são refeitas uma vez quando demoram, e a mensagem de erro sai em português.

## 1.0.0.24 — 02/10/2026
- **Clonar** um repositório do GitHub direto pela tela de adicionar.

## 1.0.0.23 — 02/10/2026
- Caminhos com acento aparecem certos e podem ser preparados.
- Link do remoto mais limpo, sem botões ao lado.

## 1.0.0.22 — 02/10/2026
- O diff mostra os acentos de arquivos em ANSI (Windows-1252), como os fontes Delphi.

## 1.0.0.21 — 01/10/2026
- **Terminal** Git Bash embutido no aplicativo, com botão para abri-lo em janela separada.

## 1.0.0.20 — 01/10/2026
- A tela de branches abre com as pastas recolhidas.

## 1.0.0.19 — 01/10/2026
- Cartão de perfil compacto, com o gráfico de contribuições.
- Grupos recolhíveis no painel.

## 1.0.0.18 — 01/10/2026
- Cartões do painel com o contorno inteiro.
- A contagem de linhas considera só os seus commits.

## 1.0.0.17 — 01/10/2026
- Várias contas do GitHub, com a conta escolhida por repositório.
- Foto no cartão de perfil e painel que não pisca ao atualizar.

## 1.0.0.16 — 01/10/2026
- O cartão do painel expande para mostrar a esteira.
- A pílula da branch não some mais ao recolher e abrir o grupo.

## 1.0.0.15 — 01/10/2026
- Pílula com a branch atual em cada repositório da árvore.
- Tela de branches organizada por pasta, com suporte a git-flow.

## 1.0.0.13 — 30/09/2026
- Esteira mostra as últimas execuções, recolhe o resto e filtra por situação.
- Painel separado por grupo, com botão de atualizar discreto.

## 1.0.0.12 — 30/09/2026
- O aplicativo abre no **Painel**, com cartões clicáveis que preenchem a largura da janela.

## 1.0.0.11 — 30/09/2026
- **Novidades**: changelog dentro do aplicativo, lido das releases do GitHub.
- Aba **Leia-me** com o README do repositório renderizado, incluindo tabelas e imagens.
- Cartão de perfil no painel geral e contagem de pull requests abertos em cada cartão.
- Estilo minimalista da árvore, com a opção de voltar às pílulas.
- A esteira passa a mostrar também os builds disparados por tag.

## 1.0.0.10 — 30/09/2026
- **Painel** de repositórios por grupo e para o workspace inteiro: branch, pendências e situação da esteira em cartões.
- A atualização automática deixou de piscar o botão "Atualizar todos".

## 1.0.0.9 — 30/09/2026
- O caminho do modo portátil não some mais da tela quando a troca falha.
- Rodapé alinhado, e o ícone de atualização acende quando há versão nova.

## 1.0.0.8 — 30/09/2026
- Ícone no rodapé, ao lado da versão, para procurar atualização na hora.

## 1.0.0.7 — 30/09/2026
- A esteira se atualiza sozinha enquanto a janela está aberta, sem perder a rolagem nem a seleção.

## 1.0.0.6 — 30/09/2026
- Botões do corpo dos diálogos menores e discretos.
- Barra de rolagem fina.

## 1.0.0.5 — 30/09/2026
- **Modo portátil** opcional: guardar as configurações junto do executável.

## 1.0.0.4 — 30/09/2026
- A atualização automática reconhece o executável de arquivo único mesmo quando ele foi renomeado.
- **Procurar agora** nas Preferências.

## 1.0.0.3 — 30/09/2026
- Rodapé de Configurar Repositório centralizado.

## 1.0.0.2 — 30/09/2026
- Ctrl+F leva ao filtro de repositórios; Esc limpa.
- **Atualização automática**: o aplicativo avisa quando sai versão nova, baixa, troca e reabre.
- A versão aparece na barra de status.

## 1.0.0.1 — 30/09/2026
- Primeira versão publicada: grupos na sidebar, par Origem × Destino, alterações com diff e preparação por bloco, histórico com grafo, branches, stash e esteira do GitHub Actions.
- Dois executáveis por release: o que depende do .NET 8 e o autossuficiente.
