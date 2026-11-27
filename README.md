# Amazon Merge

Jogo casual de puzzle 2D baseado em física (estilo *Suika*), ambientado na fauna brasileira, desenvolvido em Unity e C# para dispositivos Android e Web.

📱 **[Jogar na Google Play Store](https://play.google.com/store/apps/details?id=com.StarlessCityWorks.AmazonMerge)** | 🌐 **[Jogar no navegador (itch.io)](https://tokopk.itch.io/amazon-merge)**

<img width="360" height="780" alt="WhatsAppVideo2026-11-27at10 13 59-ezgif com-optimize" src="https://github.com/user-attachments/assets/174d8dd2-3f77-458f-91ca-d00241c52813" />

## Objetivo Técnico

Projeto construído para dominar o ciclo completo de desenvolvimento e publicação mobile: desde a estruturação da lógica em C# e otimização de memória até a compilação nativa e distribuição em Produção no Google Play Console.

## Arquitetura e Decisões Técnicas

- **Object Pooling (`Queue<GameObject>`):** Implementação de fila de reutilização para os animais em cena, eliminando chamadas constantes de `Instantiate` e `Destroy` e evitando picos de coleta de lixo (*Garbage Collector*) no Android.
- **Lógica de Fusão (Merge) e Física 2D:** Verificação de colisão entre entidades de mesmo nível com controle de estado para impedir fusões duplicadas no mesmo frame, promovendo o objeto para o nível seguinte da cadeia.
- **Controle de Input e Spawning:** Mapeamento de toque na tela para coordenadas do mundo (`ScreenToWorldPoint`) com restrição de limites laterais e *cooldown* de lançamento.
- **Localização Dinâmica:** Suporte nativo para alternância entre Português (PT-BR) e Inglês (EN-US).

## Build, Versionamento e Deploy

- **Backend e Arquitetura:** Compilação em **IL2CPP** com suporte **ARM64**, empacotada em formato `.aab` (*Android App Bundle*).
- **Controle de Versão:** Repositório dividido entre a branch `main` (build principal para Android) e a branch `webgl` (adaptação para execução em navegadores).
- **Publicação:** Configuração completa de assinatura (Keystore), classificação etária (IARC), segurança de dados (*Data Safety*) e publicação em **Produção** no Google Play Console.

## Tecnologias Utilizadas

- Unity (2D Physics / URP)
- C#
- Git & GitHub
- Google Play Console

