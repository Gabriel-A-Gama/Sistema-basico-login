<?php
$host = "localhost";
$usuario = "root";
$senha = "";
$banco = "seminario";

// $ipExterno = file_get_contents('https://api.ipify.org?format=json');
// $ipExterno = json_decode($ipExterno, true)['ip'];
// Conexão com o banco de dados
$conexao = mysqli_connect($host, $usuario, $senha, $banco);

// Verifica se houve erro na conexão
if (mysqli_connect_errno()) {
    echo "Erro ao conectar ao banco de dados: " . mysqli_connect_error();
    exit();
}

// Verifica se foram enviados os parâmetros via GET
if (isset($_GET['usuario']) && isset($_GET['senha'])) {
    $usuario = mysqli_real_escape_string($conexao, $_GET['usuario']);
    $senha = mysqli_real_escape_string($conexao, $_GET['senha']);

    $query = "SELECT * FROM usuarios WHERE usuario = '{$usuario}'";
    $resultado = mysqli_query($conexao, $query);

    // Verifica se encontrou uma chave única
    if (mysqli_num_rows($resultado) > 0) {
        $usuario = mysqli_fetch_assoc($resultado);
        

        // Verifica se o HWID cadastrado é igual ao fornecido
        if ($usuario['senha'] == $senha) {
            echo "Logado";
            exit();
        }
        else
        {
            echo "Senha incorreta";
            exit();
        }
    }
    else
    {
        echo "Login inexistente";
            exit();
    }
} 
else {
    echo "Erro: parametros nao informados.";
}
?>
