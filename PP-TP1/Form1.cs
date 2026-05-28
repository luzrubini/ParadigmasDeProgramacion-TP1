using System.Collections.Generic;
namespace PP_TP1
{
    public partial class form1 : Form
    {
        private List<Personaje> listaPersonajes = new();
        private int _proximoID = 1;

        public form1()
        {
            InitializeComponent();
            cmbClase.DataSource = Enum.GetValues(typeof(ClasePersonaje));
            dtpFechaCreacion.Value = DateTime.Now;
            dtpFechaIngreso.Value = DateTime.Now;
            LimpiarCampos();
        }

        private int ObtenerSiguienteID()
        {
            return _proximoID++;
        }

        private int ObtenerProximoID()
        {
            return _proximoID;
        }

        private void LimpiarCampos()
        {
            txtID.Text = ObtenerProximoID().ToString();
            txtNombre.Clear();
            cmbClase.SelectedIndex = 0;
            numNivel.Value = 1;
            numMisiones.Value = 0;
            txtAntiguedad.Clear();
            txtMisionesRestantes.Clear();
            txtEdadIngreso.Clear();
            chkActivo.Checked = false;
            dtpFechaCreacion.Value = DateTime.Now;
            dtpFechaIngreso.Value = DateTime.Now;
        }

        private void ActualizarGrilla()
        {
            dgvPersonajes.DataSource = null;
            dgvPersonajes.DataSource = listaPersonajes;
        }

        private void btnAgregar_Click(object sender, EventArgs e)
        {
            if (string.IsNullOrWhiteSpace(txtNombre.Text))
            {
                MessageBox.Show("Por favor ingresa un nombre");
                return;
            }

            int id = ObtenerSiguienteID();

            Personaje p = new(
                id,
                txtNombre.Text,
                (ClasePersonaje)(cmbClase.SelectedItem ?? ClasePersonaje.Guerrero),
                (int)numNivel.Value,
                dtpFechaCreacion.Value,
                dtpFechaIngreso.Value,
                chkActivo.Checked,
                (int)numMisiones.Value
            );

            listaPersonajes.Add(p);
            ActualizarGrilla();
            MessageBox.Show($"Personaje agregado correctamente (ID: {id})");
            LimpiarCampos();
            txtNombre.Focus();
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
            p.ActualizarMisiones((int)numMisiones.Value);
            p.ActualizarFechas(dtpFechaCreacion.Value, dtpFechaIngreso.Value);

            ActualizarGrilla();
            dgvPersonajes.Refresh();
            MessageBox.Show("Personaje modificado correctamente");
            LimpiarCampos();
            txtID.Focus();
        }

        private void btnEliminar_Click(object sender,EventArgs e)
        {
            if (dgvPersonajes.CurrentRow?.DataBoundItem == null)
                return;

            Personaje p =(Personaje)dgvPersonajes.CurrentRow.DataBoundItem;
            MessageBox.Show($"Personaje eliminado:\n" +$"{p.ID} - {p.Nombre} - {p.Clase}");
            listaPersonajes.Remove(p);
            GC.Collect();
            GC.WaitForPendingFinalizers();

            ActualizarGrilla();
            LimpiarCampos();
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
            numMisiones.Value = p.ObtenerMisionesCompletadas();
            chkActivo.Checked = p.Activo;
            dtpFechaCreacion.Value = p.ObtenerFechaCreacion();
            dtpFechaIngreso.Value = p.ObtenerFechaIngreso();
            txtAntiguedad.Text = $"{p.Antiguedad("dias")} días";
            txtMisionesRestantes.Text = $"{p.MisionesRestantes()} misiones";
            txtEdadIngreso.Text = $"{p.EdadDeIngreso()} años";
        }

        private void btnLimpiar_Click(object sender, EventArgs e)
        {
            LimpiarCampos();
            dgvPersonajes.ClearSelection();
            txtNombre.Focus();
        }
    }
}