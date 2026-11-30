# language: pt-BR
Funcionalidade: Company - Leitura

Como membro da equipe da Jotanunes
Quero consultar as empresas fornecedoras cadastradas
Para acompanhar a situação de cada uma

Contexto:
    Dado que existe uma empresa cadastrada com CNPJ "11.222.333/0001-81"
    E que existe outra empresa cadastrada

Cenário: Listar empresas filtrando pelo CNPJ
    Quando eu listar as empresas filtrando pelo CNPJ "11.222.333/0001-81"
    Então eu recebo uma resposta 200 OK
    E a listagem de empresas contém apenas a empresa cadastrada

Cenário: Listar empresas ordenando pela razão social em ordem decrescente
    Quando eu listar as empresas ordenando por "CorporateName" na direção "Descending"
    Então eu recebo uma resposta 200 OK
    E a primeira empresa da listagem deve ser a outra empresa cadastrada

Cenário: Listar sem repetição as empresas com solicitação não cancelada na obra
    Dado que existe uma obra cadastrada
    E que existe uma solicitação de material concluída para a empresa e a obra cadastradas
    E que existe uma solicitação de material aberta para a empresa e a obra cadastradas
    E que existe uma solicitação de material cancelada para a outra empresa e a obra cadastrada
    Quando eu listar as empresas da obra cadastrada
    Então eu recebo uma resposta 200 OK
    E a listagem de empresas contém apenas a empresa cadastrada
    E o total da listagem de empresas deve ser 1

Cenário: Paginar e ordenar as empresas únicas da obra
    Dado que existe uma obra cadastrada
    E que existe uma solicitação de material concluída para a empresa e a obra cadastradas
    E que existe uma solicitação de material aberta para a empresa e a obra cadastradas
    E que existe uma solicitação de material aberta para a outra empresa e a obra cadastrada
    Quando eu listar as empresas da obra cadastrada com os parâmetros "&pageSize=1&pageNumber=2&orderBy=CorporateName&orderDirection=Descending"
    Então eu recebo uma resposta 200 OK
    E a listagem de empresas contém apenas a empresa cadastrada
    E o total da listagem de empresas deve ser 2

Cenário: Pesquisar entre as empresas da obra
    Dado que existe uma obra cadastrada
    E que existe uma solicitação de material aberta para a empresa e a obra cadastradas
    E que existe uma solicitação de material aberta para a outra empresa e a obra cadastrada
    Quando eu listar as empresas da obra cadastrada com os parâmetros "&corporateName=construtora teste"
    Então eu recebo uma resposta 200 OK
    E a listagem de empresas contém apenas a empresa cadastrada
    E o total da listagem de empresas deve ser 1

Cenário: Não listar empresas de uma obra excluída
    Dado que existe outra obra cadastrada
    E que existe uma solicitação de material aberta para a empresa cadastrada e a outra obra
    E que a outra obra foi excluída
    Quando eu listar as empresas da outra obra
    Então eu recebo uma resposta 200 OK
    E o total da listagem de empresas deve ser 0

Cenário: Não permitir ordenar as empresas por um campo desconhecido
    Quando eu listar as empresas ordenando por "RazaoSocial" na direção "Ascending"
    Então eu recebo uma resposta 400 Bad Request

Cenário: Consultar uma empresa pelo identificador
    Quando eu consultar a empresa cadastrada
    Então eu recebo uma resposta 200 OK
    E os dados retornados devem ser da empresa cadastrada

Cenário: Consultar uma empresa inexistente
    Quando eu consultar uma empresa inexistente
    Então eu recebo uma resposta 404 Not Found
    E eu recebo uma resposta de erro com a mensagem "Empresa não encontrada"
