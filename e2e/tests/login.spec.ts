import { test, expect } from '@playwright/test'

test('la página de login carga y muestra el formulario', async ({ page }) => {
  await page.goto('/login')

  await expect(page.getByRole('heading', { name: 'TechAsset' })).toBeVisible()
  await expect(page.getByLabel('Correo electrónico')).toBeVisible()
  await expect(page.getByLabel('Contraseña')).toBeVisible()
  await expect(page.getByRole('button', { name: 'Entrar' })).toBeVisible()
})
