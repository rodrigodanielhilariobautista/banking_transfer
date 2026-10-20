
echo "1. Verificar PostgreSQL"
if ! pg_isready -q; then
    brew services start postgresql@15
    sleep 2
fi

echo ""
echo "2. Script Schema"
psql -d banking_demo -f 001_schema.sql

echo ""
echo "3. Script. Datos"
psql -d banking_demo -f 002_seed.sql

echo ""
echo "4. Resultados"
echo "   Tablas creadas:"
psql -d banking_demo -c "\dt"

echo ""
echo "   Resumen de datos:"
psql -d banking_demo -c "SELECT 'Cuentas: ' || COUNT(*) FROM accounts;"
psql -d banking_demo -c "SELECT 'Beneficiarios: ' || COUNT(*) FROM beneficiaries;"
psql -d banking_demo -c "SELECT 'Beneficiarios activos: ' || COUNT(*) FROM beneficiaries WHERE is_active = true;"
psql -d banking_demo -c "SELECT 'Transferencias: ' || COUNT(*) FROM transfers;"
