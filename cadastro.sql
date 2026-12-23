-- phpMyAdmin SQL Dump
-- version 5.2.1
-- https://www.phpmyadmin.net/
--
-- Host: 127.0.0.1
-- Tempo de geração: 22/08/2026 às 01:46
-- Versão do servidor: 10.4.32-MariaDB
-- Versão do PHP: 8.2.12

SET SQL_MODE = "NO_AUTO_VALUE_ON_ZERO";
START TRANSACTION;
SET time_zone = "+00:00";


/*!40101 SET @OLD_CHARACTER_SET_CLIENT=@@CHARACTER_SET_CLIENT */;
/*!40101 SET @OLD_CHARACTER_SET_RESULTS=@@CHARACTER_SET_RESULTS */;
/*!40101 SET @OLD_COLLATION_CONNECTION=@@COLLATION_CONNECTION */;
/*!40101 SET NAMES utf8mb4 */;

--
-- Banco de dados: `cadastro`
--
CREATE DATABASE IF NOT EXISTS `cadastro` DEFAULT CHARACTER SET utf8mb4 COLLATE utf8mb4_general_ci;
USE `cadastro`;

-- --------------------------------------------------------

--
-- Estrutura para tabela `tab_fones`
--

CREATE TABLE `tab_fones` (
  `id_fone` int(11) NOT NULL,
  `id_pessoa` int(11) NOT NULL,
  `fone` varchar(15) NOT NULL
) ENGINE=InnoDB DEFAULT CHARSET=utf8mb4 COLLATE=utf8mb4_general_ci;

--
-- Despejando dados para a tabela `tab_fones`
--

INSERT INTO `tab_fones` (`id_fone`, `id_pessoa`, `fone`) VALUES
(1, 2, '(11) 94654-6465');

-- --------------------------------------------------------

--
-- Estrutura para tabela `tab_pessoas`
--

CREATE TABLE `tab_pessoas` (
  `id_pessoa` int(11) NOT NULL,
  `nome` varchar(50) NOT NULL,
  `email` varchar(50) NOT NULL,
  `dtnasc` date NOT NULL,
  `sexo` varchar(20) NOT NULL,
  `foto` varchar(50) NOT NULL,
  `ativo` int(1) NOT NULL
) ENGINE=InnoDB DEFAULT CHARSET=utf8mb4 COLLATE=utf8mb4_general_ci;

--
-- Despejando dados para a tabela `tab_pessoas`
--

INSERT INTO `tab_pessoas` (`id_pessoa`, `nome`, `email`, `dtnasc`, `sexo`, `foto`, `ativo`) VALUES
(1, 'Alexandre', 'alex@gmail.com', '1993-06-16', 'Masculino', 'alexandre.jpg', 1),
(2, 'Beto', 'beto@gmail.com', '2020-05-19', 'Masculino', 'beto.jpg', 1);

-- --------------------------------------------------------

--
-- Estrutura para tabela `tab_usuarios`
--

CREATE TABLE `tab_usuarios` (
  `id_usuario` int(11) NOT NULL,
  `nome` varchar(50) NOT NULL,
  `email` varchar(50) NOT NULL,
  `login` varchar(20) NOT NULL,
  `senha` varchar(100) DEFAULT NULL,
  `nivel` int(11) NOT NULL,
  `ativo` int(11) NOT NULL
) ENGINE=InnoDB DEFAULT CHARSET=utf8mb4 COLLATE=utf8mb4_general_ci;

--
-- Despejando dados para a tabela `tab_usuarios`
--

INSERT INTO `tab_usuarios` (`id_usuario`, `nome`, `email`, `login`, `senha`, `nivel`, `ativo`) VALUES
(1, 'Fábio Corrêa', 'shefarol@hotmail.com', 'admin', '$2a$11$TIcIq.2C/qX3idZHopk/nOj1IMqn6nH9WQ.ZhnH3vI3AO1msYx52m', 0, 1),
(2, 'Simone', 'simone@gmail.com', 'simone', NULL, 1, 1);

--
-- Índices para tabelas despejadas
--

--
-- Índices de tabela `tab_fones`
--
ALTER TABLE `tab_fones`
  ADD PRIMARY KEY (`id_fone`),
  ADD KEY `fk_id_pessoa` (`id_pessoa`);

--
-- Índices de tabela `tab_pessoas`
--
ALTER TABLE `tab_pessoas`
  ADD PRIMARY KEY (`id_pessoa`);

--
-- Índices de tabela `tab_usuarios`
--
ALTER TABLE `tab_usuarios`
  ADD PRIMARY KEY (`id_usuario`);

--
-- AUTO_INCREMENT para tabelas despejadas
--

--
-- AUTO_INCREMENT de tabela `tab_fones`
--
ALTER TABLE `tab_fones`
  MODIFY `id_fone` int(11) NOT NULL AUTO_INCREMENT, AUTO_INCREMENT=2;

--
-- AUTO_INCREMENT de tabela `tab_pessoas`
--
ALTER TABLE `tab_pessoas`
  MODIFY `id_pessoa` int(11) NOT NULL AUTO_INCREMENT, AUTO_INCREMENT=3;

--
-- AUTO_INCREMENT de tabela `tab_usuarios`
--
ALTER TABLE `tab_usuarios`
  MODIFY `id_usuario` int(11) NOT NULL AUTO_INCREMENT, AUTO_INCREMENT=3;

--
-- Restrições para tabelas despejadas
--

--
-- Restrições para tabelas `tab_fones`
--
ALTER TABLE `tab_fones`
  ADD CONSTRAINT `tab_fones_ibfk_1` FOREIGN KEY (`id_pessoa`) REFERENCES `tab_pessoas` (`id_pessoa`) ON DELETE NO ACTION ON UPDATE CASCADE;
COMMIT;

/*!40101 SET CHARACTER_SET_CLIENT=@OLD_CHARACTER_SET_CLIENT */;
/*!40101 SET CHARACTER_SET_RESULTS=@OLD_CHARACTER_SET_RESULTS */;
/*!40101 SET COLLATION_CONNECTION=@OLD_COLLATION_CONNECTION */;
