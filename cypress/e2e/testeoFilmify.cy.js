describe('Pruebas de Inicio de Sesión de Filmify', () => {
  beforeEach(() => {
    cy.session('user', () => {
      cy.visit('https://localhost:7193/Usuarios/Login');
      cy.get('#Email').type('josedcm9@gmail.com');
      cy.get('#PasswordHash').type('David2004');
      cy.get('.btn.btn-primary.btn-lg').click();
      cy.wait(2000);
    });
  });

  it('Debería cargar correctamente la página principal después de iniciar sesión', () => {

    cy.visit('https://localhost:7193/Home'); 
    cy.get('h1').should('contain', 'Bienvenido'); 
  });

  it('Debería cargar la tabla y mostrar los datos correctamente', () => {
    //entramos a favoritos
    cy.visit('https://localhost:7193/Favoritos'); 

    //verificamos que la tabla exista, y que muestre al menos una fila de datos
    cy.get('table').should('exist'); 
    cy.get('table tbody tr').its('length').should('be.gte', 1);
  });

  it('Debería cerrarse la sesión correctamente', () => {
      //entramos a home
      cy.visit('https://localhost:7193/Home');

      //clickeamos boton de cerrar sesion
      cy.get('button.btn-outline-danger').click(); 

      //redirige a home
      cy.url().should('include', 'https://localhost:7193');
    
      //tratamos de entrar a favoritos
      cy.visit('https://localhost:7193/Favoritos');
    
      //como ya cerró sesión, debe redirigir a login
      cy.url().should('include', 'https://localhost:7193/Usuarios/Login');
  });
  

});