# 🛡️ XSSDetector

## 📌 Objetivo

O XSSDetector é uma aplicação de console desenvolvida em C# com o objetivo de simular a identificação de possíveis ataques do tipo Cross-Site Scripting (XSS) em entradas fornecidas pelo usuário.

O sistema analisa o texto digitado, identifica padrões associados a scripts maliciosos e classifica o nível de risco com base na quantidade de ocorrências detectadas.

---

## 🛠 Tecnologias Utilizadas

- C#
- .NET
- Aplicação Console
- Programação Orientada a Objetos

---

## 🔎 Conceito de Segurança

O projeto simula a detecção de padrões comuns utilizados em ataques XSS, como:

- `<script>`
- `</script>`
- `javascript:`
- `onerror=`
- `onload=`

Esses padrões são frequentemente explorados para injeção de código malicioso em aplicações web.

---

## ⚙️ Funcionamento

1. O usuário insere um texto.
2. O sistema converte o texto para minúsculo (normalização).
3. O programa verifica quantos padrões suspeitos estão presentes.
4. O nível de risco é classificado conforme a quantidade encontrada:

| Ocorrências | Classificação |
|------------|--------------|
| 0 | Seguro |
| 1 | Suspeito |
| 2 | Perigoso |
| 3 | Ataque Crítico |
| 4 ou mais | Ataque Extremamente Crítico |

5. O programa é encerrado ao digitar `exit`.

---

## 🧠 Conceitos Aplicados

- Estruturas de repetição (`for`, `foreach`, `while`)
- Uso do método `Contains()` para análise de padrões
- Normalização de dados (`ToLower()`)
- Estrutura `switch`
- Contagem de ocorrências
- Simulação de classificação de risco

---

## 🚀 Como Executar

1. Clone o repositório:
https://github.com/DevNET-C/XSSDetector.git

2. Acesse a pasta do projeto:
cd XSSDetector

3. Execute o projeto:
dotnet run

---

## 🎯 Finalidade Educacional

Este projeto foi desenvolvido com foco educacional para praticar:

- Lógica de programação
- Estruturas de controle
- Simulação de mecanismos básicos de defesa contra ataques web
- Análise simples de padrões maliciosos

---

## 🔮 Melhorias Futuras

- Utilizar expressões regulares (Regex) para análise mais robusta
- Implementar logs de eventos suspeitos
- Separar responsabilidades em múltiplas classes
- Criar versão web simulando validação de formulários
- Implementar sistema de pontuação ponderada por tipo de padrão

