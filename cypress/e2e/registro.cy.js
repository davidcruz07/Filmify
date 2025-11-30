describe('template spec', () => {
  it('registrar un usuario', () => {
    cy.visit('https://localhost:7193/Usuarios/Registro');
    cy.get('#Nombre').type('UsuarioPrueba1');
    cy.get('#Email').type('usuarioprueba1@example.com');
    cy.get('#PasswordHash').type('Prueba1234');
    cy.get('#Bio').type('Prueba1234');
    cy.get('.btn.btn-primary.btn-lg').click();
  })
  it('Iniciar sesión con el usuario registrado', () => {
    cy.visit('https://localhost:7193/Usuarios/Login');
    cy.get('#Email').type('usuarioprueba1@example.com');
    cy.get('#PasswordHash').type('Prueba1234');
    cy.get('.btn.btn-primary.btn-lg').click();
    cy.wait(2000);
  })
})