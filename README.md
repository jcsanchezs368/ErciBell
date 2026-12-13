# ErciBell
ErciBell es una aplicación de escritorio destinada a gestionar los alimentos, menús y categorías ofertadas por la taquería ErciBell.

Esta aplicación combina tecnologías de Avalonia y SukiUI (para el apartado visual de la aplicación), CSharp (para la funcionalidad y conexión entre todas las tecnologías), N8N (para comunicar la aplicación con la base de datos), PostgreSQL (la base de datos de la aplicación), y Dropbox (para la gestión de las imágenes de los alimentos).

## 1. Menú principal. 🪟
Menú principal de la aplicación con cuatro botones que dirigen a las cuatro vistas principales de la aplicación.
<img width="2557" height="1380" alt="image" src="https://github.com/user-attachments/assets/bb7e0449-745e-4a47-97da-2689991b5f0b" />

## 2. Consultar Alimentos. 🔍
Desde esta vista se podrán observar todos los alimentos almacenados en la base de datos de PostgreSQL en formato de lista.
<img width="2557" height="1372" alt="image" src="https://github.com/user-attachments/assets/b47ba02d-2ca1-4dde-9b66-e68a3154f0a1" />

### 2.1. Editar un Alimento (Diálogo). ✏️
Al hacer doble clic sobre un alimento en la vista 'Consultar Alimentos' se abrirá un diálogo desde el que podrás editar toda la información del alimento.
<img width="2557" height="1376" alt="image" src="https://github.com/user-attachments/assets/8cb9759a-fa07-46dc-9f3e-8a4bc3288f95" />

## 3. Crear categoría. 📂
Vista que permite crear una categoría para los alimentos con validación de campos.
<img width="2557" height="1372" alt="image" src="https://github.com/user-attachments/assets/ef31e217-70ea-4042-a7f8-9c801703af9e" />


## 4. Crear menú. 📋
Vista que permite crear un menú con validación de campos.
<img width="2557" height="1376" alt="image" src="https://github.com/user-attachments/assets/3bce1146-84d0-42e5-aac8-64a9a77cc975" />


## 5. Insertar alimento. 🌮
Vista que permite crear un alimento, habrá dos desplegables que cargarán las categorías y los menús que están insertados en la base de datos. El formulario tiene validación de campos para evitar algún campo vacío o invalido.
<img width="2557" height="1372" alt="image" src="https://github.com/user-attachments/assets/a4ddec13-acb3-4211-9876-377fd83d63d0" />


Aplicación desarrollada por:
@mpgiker06 & @jcsanchezs368
