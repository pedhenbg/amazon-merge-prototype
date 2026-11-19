# Amazon Merge

Jogo casual de puzzle 2D baseado em física (estilo *Suika*), ambientado na fauna brasileira, desenvolvido em Unity e C# para dispositivos Android.


## Objetivo Técnico

Projeto construído para dominar o ciclo completo de desenvolvimento e publicação mobile: desde a estruturação da lógica em C# e otimização de memória até a compilação nativa e distribuição no Google Play Console.

## Arquitetura e Decisões Técnicas

* **Object Pooling (`Queue<GameObject>`):** Implementação de fila de reutilização para os animais em cena, eliminando chamadas constantes de `Instantiate` e `Destroy` e evitando picos de coleta de lixo (*Garbage Collector*) no Android.
* **Lógica de Fusão (Merge) e Física 2D:** Verificação de colisão entre entidades de mesmo nível com controle de estado para impedir fusões duplicadas no mesmo frame, promovendo o objeto para o nível seguinte da cadeia.
* **Controle de Input e Spawning:** Mapeamento de toque na tela para coordenadas do mundo (`ScreenToWorldPoint`) com restrição de limites laterais e *cooldown* de lançamento.

## Build, Versionamento e Deploy

* **Backend e Arquitetura:** Compilação em **IL2CPP** com suporte **ARM64**, empacotada em formato `.aab` (*Android App Bundle*).
* **Controle de Versão:** Repositório dividido entre a branch `main` (build principal para Android) e a branch `webgl` (adaptação para execução em navegadores).
* **Publicação:** Configuração completa de assinatura (Keystore), classificação etária (IARC), segurança de dados (*Data Safety*) e distribuição na faixa de Teste Fechado do Google Play Console.

## Tecnologias Utilizadas

* Unity (2D Physics / URP)
* C#
* Git & GitHub
* Google Play Console
