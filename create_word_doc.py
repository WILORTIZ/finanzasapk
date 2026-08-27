import docx
from docx.shared import Inches, Pt, RGBColor
from docx.enum.text import WD_ALIGN_PARAGRAPH
from docx.enum.table import WD_TABLE_ALIGNMENT
from docx.oxml import OxmlElement, parse_xml
from docx.oxml.ns import nsdecls, qn

doc = docx.Document()

# Page Margins
for section in doc.sections:
    section.top_margin = Inches(1)
    section.bottom_margin = Inches(1)
    section.left_margin = Inches(1)
    section.right_margin = Inches(1)

# Title
title_p = doc.add_paragraph()
title_p.alignment = WD_ALIGN_PARAGRAPH.CENTER
run_title = title_p.add_run("GUÍA DE CREDENCIALES Y CONFIGURACIÓN IIS / SQL SERVER")
run_title.font.name = "Calibri"
run_title.font.size = Pt(20)
run_title.font.bold = True
run_title.font.color.rgb = RGBColor(245, 158, 11) # Gold

sub_p = doc.add_paragraph()
sub_p.alignment = WD_ALIGN_PARAGRAPH.CENTER
run_sub = sub_p.add_run("Sistema de Finanzas Personales & Auditoría Contable (Willian S.A.S.)")
run_sub.font.name = "Calibri"
run_sub.font.size = Pt(13)
run_sub.font.italic = True
run_sub.font.color.rgb = RGBColor(107, 114, 128)

doc.add_paragraph().paragraph_format.space_after = Pt(12)

# Helper function for headings
def add_heading(text):
    h = doc.add_paragraph()
    run = h.add_run(text)
    run.font.name = "Calibri"
    run.font.size = Pt(14)
    run.font.bold = True
    run.font.color.rgb = RGBColor(16, 185, 129) # Emerald Green
    h.paragraph_format.space_before = Pt(14)
    h.paragraph_format.space_after = Pt(6)
    return h

# Helper function for key-value
def add_field(label, val, code=False):
    p = doc.add_paragraph()
    r_label = p.add_run(f"• {label}: ")
    r_label.font.name = "Calibri"
    r_label.font.bold = True
    r_label.font.size = Pt(11)
    
    r_val = p.add_run(val)
    r_val.font.name = "Consolas" if code else "Calibri"
    r_val.font.size = Pt(10.5 if code else 11)
    if code:
        r_val.font.color.rgb = RGBColor(31, 41, 55)
    p.paragraph_format.space_after = Pt(4)

# Section 1: SQL SERVER CREDENTIALS
add_heading("1. CREDENCIALES DE BASE DE DATOS (SQL SERVER & SSMS)")

add_field("Servidor SQL Server (Instancia)", "localhost\\PROYECTO  (o .\\PROYECTO)")
add_field("Nombre de la Base de Datos", "FinanzasPersonalesDB")
add_field("Usuario SQL Authentication", "finanzas_user")
add_field("Contraseña SQL Authentication", "Finanzas2026*!")
add_field("Rol de Permisos en BD", "db_owner (Acceso total de lectura, escritura y modificaciones)")
add_field("Autenticación de Windows", "Windows Authentication (Integrated Security = True)")

doc.add_paragraph().paragraph_format.space_after = Pt(6)

p_conn1 = doc.add_paragraph()
p_conn1.add_run("Cadena de Conexión (Autenticación por Usuario SQL):").bold = True
p_conn1.paragraph_format.space_after = Pt(2)
p_c1 = doc.add_paragraph()
r_c1 = p_c1.add_run("Server=localhost\\PROYECTO;Database=FinanzasPersonalesDB;User Id=finanzas_user;Password=Finanzas2026*!;TrustServerCertificate=True;")
r_c1.font.name = "Consolas"
r_c1.font.size = Pt(9.5)

p_conn2 = doc.add_paragraph()
p_conn2.add_run("Cadena de Conexión (Autenticación Integrada Windows):").bold = True
p_conn2.paragraph_format.space_after = Pt(2)
p_c2 = doc.add_paragraph()
r_c2 = p_c2.add_run("Server=localhost\\PROYECTO;Database=FinanzasPersonalesDB;Integrated Security=True;TrustServerCertificate=True;")
r_c2.font.name = "Consolas"
r_c2.font.size = Pt(9.5)

# Section 2: CREDENCIALES DE ACCESO AL SISTEMA WEB (LOGIN)
add_heading("2. CREDENCIALES DE ACCESO AL SISTEMA WEB (USUARIO ADMINISTRADOR)")

add_field("Nombre del Administrador", "ANDRES (Willian Andrés Ortiz)")
add_field("Nombre de Usuario (Login)", "andres")
add_field("Contraseña / Clave de Acceso", "1143962290")
add_field("Rol de Sistema", "Administrador (Acceso Total)")
add_field("Ruta de Inicio de Sesión", "http://localhost:8080/Account/Login  (o http://localhost:5164/Account/Login)")
add_field("Método de Encriptación", "SHA256 Base64 Hash")

# Section 3: RUTAS Y SERVIDOR IIS
add_heading("3. RUTAS DE PROYECTO Y SERVIDOR IIS")

add_field("Código Fuente del Proyecto (C# ASP.NET Core MVC)", "d:\\antigravity\\finanza\\FinanzasWeb")
add_field("Directorio de Publicación Producción IIS", "d:\\antigravity\\finanza\\publish")
add_field("Archivo de Configuración IIS", "d:\\antigravity\\finanza\\publish\\web.config")
add_field("Servidor Dev Local (Kestrel)", "http://localhost:5164")
add_field("Servidor Producción IIS (Configurado)", "http://localhost:8080")

# Section 4: PASOS IIS MANAGER
add_heading("4. INSTRUCCIONES PARA CONFIGURAR EL SITIO EN IIS MANAGER")

steps = [
    "Abrir el Administrador de IIS presionando las teclas Win + R, escribir inetmgr y pulsar Enter.",
    "En la barra lateral izquierda, hacer clic derecho sobre 'Sitios' (Sites) y seleccionar 'Agregar sitio web...'.",
    "Establecer 'FinanzasWeb' como Nombre del sitio.",
    "Establecer 'd:\\antigravity\\finanza\\publish' como Ruta física (Physical path).",
    "Establecer '8080' (o el puerto preferido) en el campo Puerto.",
    "Ir a 'Pools de aplicaciones' (Application Pools) en la barra lateral izquierda.",
    "Seleccionar 'FinanzasWeb', hacer clic en 'Configuración básica' y cambiar la versión de .NET CLR a: 'Sin código administrado' (No Managed Code).",
    "Hacer clic en Aceptar. El sitio web estará 100% operativo en http://localhost:8080."
]

for i, s in enumerate(steps, 1):
    p = doc.add_paragraph()
    r = p.add_run(f"Paso {i}: ")
    r.bold = True
    r.font.name = "Calibri"
    r.font.color.rgb = RGBColor(245, 158, 11)
    p.add_run(s).font.name = "Calibri"
    p.paragraph_format.space_after = Pt(4)

# Section 5: SUMMARY TABLE OF BASELINE BALANCES
add_heading("5. RESUMEN DE SALDOS BASE AUDITADOS (MES 0 - AGOSTO 2026)")

table = doc.add_table(rows=1, cols=3)
table.alignment = WD_TABLE_ALIGNMENT.CENTER
hdr_cells = table.rows[0].cells
hdr_titles = ["Cuenta / Rubro", "Categoría / Estado", "Monto Saldo (COP)"]
for j, title in enumerate(hdr_titles):
    hdr_cells[j].text = title
    hdr_cells[j].paragraphs[0].runs[0].font.bold = True
    hdr_cells[j].paragraphs[0].runs[0].font.color.rgb = RGBColor(255, 255, 255)
    shading_elm = parse_xml(r'<w:shd {} w:fill="111827"/>'.format(nsdecls('w')))
    hdr_cells[j]._tc.get_or_add_tcPr().append(shading_elm)

rows_data = [
    ("Efectivo Físico (Caja Maestra)", "Liquidez Disponible", "$30.000,00"),
    ("Ualá (Cuenta Remunerada 5% E.A.)", "Liquidez Disponible", "$565,90"),
    ("Cuentas por Cobrar (Jhoana $130k + Gerson $40k)", "Cartera a Favor", "$170.000,00"),
    ("Banco Agrario (Préstamo)", "Pasivo / Deuda", "$5.533.845,00"),
    ("Préstamo Nubank (48 cuotas)", "Pasivo / Deuda", "$3.941.102,43"),
    ("Tarjeta de Crédito Nubank (Cupo $400k)", "Pasivo Revolvente", "$398.664,25"),
    ("Don Diego (Préstamo)", "Pasivo Tercero", "$400.000,00"),
    ("Denia (Préstamo)", "Pasivo Tercero", "$100.000,00"),
    ("Jhoana / Papá / Paola", "Pasivos Familiares", "$200.000,00")
]

for row in rows_data:
    row_cells = table.add_row().cells
    row_cells[0].text = row[0]
    row_cells[1].text = row[1]
    row_cells[2].text = row[2]
    row_cells[2].paragraphs[0].alignment = WD_ALIGN_PARAGRAPH.RIGHT

doc.save("d:\\antigravity\\finanza\\Credenciales_Finanzas_IIS_SQLServer.docx")
print("Word document created successfully at d:\\antigravity\\finanza\\Credenciales_Finanzas_IIS_SQLServer.docx")
