// escopo: Criar uma Classe, é o MÓDULO!
// O ideal é uma Classe por Arquivo
// Classe estática e pública
static class Saude // Escopo/Contexto
{

  // Os métodos (funções dentro de uma classe)
  // function imc(peso, altura) {}
  // O contrato é mais estrito!

  public static double Imc(double peso, double altura)
  {
    return peso / Math.Pow(altura, 2);
  }


}

// public static class Outra {}
// public static class Outra1 {}
// public static class Outra2 {}