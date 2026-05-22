using System.Collections.Generic;
namespace PP_TP1
{
    public partial class form1 : Form
    {
        private List<Personaje> listaPersonajes = new();


        public form1()
        {
            InitializeComponent();
            cmbClase.DataSource = Enum.GetValues(typeof(ClasePersonaje));
            dtpFechaCreacion.Value = DateTime.Now;
            dtpFechaIngreso.Value = DateTime.Now;
        }

        private void LimpiarCampos()
        {
            txtID.Clear();
            txtNombre.Clear();
            cmbClase.SelectedIndex = 0;
            numNivel.Value = 0;
            numMisiones.Value = 0;
            txtAntiguedad.Clear();
            txtMisionesRestantes.Clear();
            txtEdadIngreso.Clear();
            chkActivo.Checked = false;
        }

        private void ActualizarGrilla()
        {
            dgvPersonajes.DataSource = null;
            dgvPersonajes.DataSource = listaPersonajes;
        }

        private void btnAgregar_Click(object sender, EventArgs e)
        {
            if (string.IsNullOrWhiteSpace(txtID.Text) || !int.TryParse(txtID.Text, out int id))
            {
                MessageBox.Show("Por favor ingresa un ID válido");
                return;
            }

            if (string.IsNullOrWhiteSpace(txtNombre.Text))
            {
                MessageBox.Show("Por favor ingresa un nombre");
                return;
            }

            if (listaPersonajes.Any(p => p.ID == id))
            {
                MessageBox.Show("Ya existe un personaje con ese ID");
                return;
            }

            Personaje p = new()
            {
                ID = id,
                Nombre = txtNombre.Text,
                Clase = (ClasePersonaje)(cmbClase.SelectedItem ?? ClasePersonaje.Guerrero),
                Nivel = (int)numNivel.Value,
                Activo = chkActivo.Checked,
                MisionesCompletadas = (int)numMisiones.Value,
                FechaCreacion = dtpFechaCreacion.Value,
                FechaIngreso = dtpFechaIngreso.Value
            };

            listaPersonajes.Add(p);
            ActualizarGrilla();
            MessageBox.Show("Personaje agregado correctamente");
            LimpiarCampos();
            txtID.Focus();
        }

        private void btnModificar_Click(object sender, EventArgs e)
        {
            if (dgvPersonajes.SelectedRows.Count == 0)
                return;

            DataGridViewRow fila = dgvPersonajes.SelectedRows[0];
            Personaje p = (Personaje)fila.DataBoundItem;

            p.Nombre = txtNombre.Text;
            p.Clase = (ClasePersonaje)(cmbClase.SelectedItem ?? ClasePersonaje.Guerrero);
            p.Nivel = (int)numNivel.Value;
            p.Activo = chkActivo.Checked;
            p.MisionesCompletadas = (int)numMisiones.Value;
            p.FechaCreacion = dtpFechaCreacion.Value;
            p.FechaIngreso = dtpFechaIngreso.Value;

            ActualizarGrilla();
            dgvPersonajes.Refresh();
            MessageBox.Show("Personaje modificado correctamente");
            LimpiarCampos();
            txtID.Focus();
        }

        private void btnEliminar_Click(object sender, EventArgs e)
        {
            if (dgvPersonajes.CurrentRow?.DataBoundItem == null)
                return;

            Personaje p = (Personaje)dgvPersonajes.CurrentRow.DataBoundItem;
            listaPersonajes.Remove(p);
            ActualizarGrilla();
            LimpiarCampos();
            MessageBox.Show("Personaje eliminado");
        }

        private void dgvPersonajes_CellClick(object sender, DataGridViewCellEventArgs e)
        {
            if (e.RowIndex < 0)
                return;

            Personaje p = (Personaje)dgvPersonajes.Rows[e.RowIndex].DataBoundItem;

            txtID.Text = p.ID.ToString();
            txtNombre.Text = p.Nombre;
            cmbClase.SelectedItem = p.Clase;
            numNivel.Value = p.Nivel;
            numMisiones.Value = p.MisionesCompletadas;
            chkActivo.Checked = p.Activo;
            dtpFechaCreacion.Value = p.FechaCreacion;
            dtpFechaIngreso.Value = p.FechaIngreso;
            txtAntiguedad.Text = $"{p.Antiguedad("dias")} días";
            txtMisionesRestantes.Text = $"{p.MisionesRestantes()} misiones";
            txtEdadIngreso.Text = $"{p.EdadDeIngreso()} años";
        }
    }
}