# language: pt-BR
Funcionalidade: WorkSite - Imagem

Como membro da equipe da Jotanunes
Quero associar uma imagem a cada obra
Para identificar as obras no Portal Interno

Cenário: Cadastrar uma obra com imagem
    Quando eu cadastrar a obra "Residencial Aurora" com uma imagem PNG
    Então eu recebo uma resposta 200 OK
    E a obra retornada deve ter o nome "Residencial Aurora" e renovação a cada 30 dias
    E a obra retornada deve ter imagem
    E o endereço da imagem deve devolver um arquivo "image/png"

Cenário: Cadastrar por formulário uma obra sem imagem
    Quando eu cadastrar por formulário a obra "Residencial Aurora" sem imagem
    Então eu recebo uma resposta 200 OK
    E a obra retornada não deve ter imagem

Cenário: Não cadastrar a obra quando o arquivo não é uma imagem
    Quando eu cadastrar a obra "Residencial Aurora" com um arquivo PDF como imagem
    Então eu recebo uma resposta 400 Bad Request
    E eu recebo uma resposta de erro com a mensagem "Formato de imagem não aceito. Envie PNG, JPEG ou WebP."

Cenário: Adicionar e substituir a imagem de uma obra existente
    Dado que existe uma obra cadastrada
    Quando eu enviar uma imagem PNG para a obra cadastrada
    E eu enviar uma imagem JPEG para a obra cadastrada
    Então eu recebo uma resposta 200 OK
    E o endereço da imagem deve ter mudado
    E o endereço da imagem deve devolver um arquivo "image/jpeg"

Cenário: Manter a imagem ao atualizar os dados da obra
    Dado que existe uma obra cadastrada
    E que eu enviei uma imagem PNG para a obra cadastrada
    Quando eu atualizar a obra cadastrada para "Residencial Aurora - Fase 2" com renovação a cada 15 dias
    E eu consultar a obra cadastrada
    Então eu recebo uma resposta 200 OK
    E a obra retornada deve ter o nome "Residencial Aurora - Fase 2" e renovação a cada 15 dias
    E a obra retornada deve ter imagem
    E a listagem de obras deve trazer a mesma imagem

Cenário: Remover a imagem da obra
    Dado que existe uma obra cadastrada
    E que eu enviei uma imagem PNG para a obra cadastrada
    Quando eu remover a imagem da obra cadastrada
    Então eu recebo uma resposta 200 OK
    E a obra retornada não deve ter imagem

Cenário: Consultar a imagem de uma obra sem imagem
    Dado que existe uma obra cadastrada
    Quando eu consultar a imagem da obra cadastrada
    Então eu recebo uma resposta 404 Not Found
    E eu recebo uma resposta de erro com a mensagem "Obra não possui imagem cadastrada"

Cenário: Exigir o arquivo ao enviar a imagem
    Dado que existe uma obra cadastrada
    Quando eu enviar o formulário de imagem vazio para a obra cadastrada
    Então eu recebo uma resposta 400 Bad Request

Cenário: Documentar no Swagger o cadastro de obra em JSON e por formulário
    Quando eu consultar a documentação da API
    Então eu recebo uma resposta 200 OK
    E o cadastro de obra deve aceitar "application/json" e "multipart/form-data"
