namespace AppForSEII.API.Data {
    public class SeedData {
        public static void Initialize(ApplicationDbContext dbContext, IServiceProvider serviceProvider, ILogger logger) {
            List<string> rolesNames = new List<string> { "Administrator", "Employee", "Customer" };

            var roleManager = serviceProvider.GetRequiredService<RoleManager<IdentityRole>>();
            try {
                SeedRoles(roleManager, rolesNames);
            }
            catch (Exception ex) {
                logger.LogError(ex, "An error occurred seeding the roles in the Database.");
            }

            var userManager = serviceProvider.GetRequiredService<UserManager<ApplicationUser>>();
            try {
                SeedUsers(userManager, rolesNames);
            }
            catch (Exception ex) {
                logger.LogError(ex, "An error occurred seeding the Users in the Database.");
            }

            try {
                SeedModelos3D(dbContext);
            }
            catch (Exception ex) {
                logger.LogError(ex, "An error occurred seeding the 3D models in the Database.");
            }

            try {
                SeedImpresoras3D(dbContext);
            }
            catch (Exception ex) {
                logger.LogError(ex, "An error occurred seeding the Impresoras3D in the Database.");
            }

            try {
                var elena = dbContext.Users.OfType<Cliente>().FirstOrDefault(u => u.UserName == "elena@uclm.es");
                var peter = dbContext.Users.OfType<Cliente>().FirstOrDefault(u => u.UserName == "peter@uclm.es");
                if (elena == null || peter == null)
                    logger.LogError("An error occurred seeding the ReservaImpresora in the Database: user does not exist");
                else
                    SeedReservaImpresora(dbContext, elena, peter);
            }
            catch (Exception ex) {
                logger.LogError(ex, "An error occurred seeding the ReservaImpresora in the Database.");
            }

            try {
                SeedAccesorios(dbContext);
            }
            catch (Exception ex) {
                logger.LogError(ex, "An error occurred seeding the Accesorios in the Database.");
            }

            try {
                var elena = dbContext.Users.OfType<Cliente>().FirstOrDefault(u => u.UserName == "elena@uclm.es");
                var peter = dbContext.Users.OfType<Cliente>().FirstOrDefault(u => u.UserName == "peter@uclm.es");
                if (elena == null || peter == null)
                    logger.LogError("An error occurred seeding the CompraAccesorios in the Database: user does not exist");
                else
                    SeedCompraAccesorios(dbContext, elena, peter);
            }
            catch (Exception ex) {
                logger.LogError(ex, "An error occurred seeding the CompraAccesorios in the Database.");
            }

            try {
                var elena = dbContext.Users.OfType<Cliente>().FirstOrDefault(u => u.UserName == "elena@uclm.es");
                var peter = dbContext.Users.OfType<Cliente>().FirstOrDefault(u => u.UserName == "peter@uclm.es");
                if (elena == null || peter == null)
                    logger.LogError("An error occurred seeding the CompraModelo3D in the Database: user does not exist");
                else
                    SeedCompraModelo3D(dbContext, elena, peter);
            }
            catch (Exception ex) {
                logger.LogError(ex, "An error occurred seeding the CompraModelo3D in the Database.");
            }

            try {
                SeedPiezas3D(dbContext);
            }
            catch (Exception ex) {
                logger.LogError(ex, "An error occurred seeding the Piezas3D in the Database.");
            }
        }

        public static void SeedRoles(RoleManager<IdentityRole> roleManager, List<string> roles) {

            foreach (string roleName in roles) {
                //it checks such role does not exist in the database 
                if (!roleManager.RoleExistsAsync(roleName).Result) {
                    IdentityRole role = new IdentityRole();
                    role.Name = roleName;
                    role.NormalizedName = roleName;
                    IdentityResult roleResult = roleManager.CreateAsync(role).Result;
                }
            }

        }

        public static void SeedUsers(UserManager<ApplicationUser> userManager, List<string> roles) {
            //first, it checks the user does not already exist in the DB
            if (userManager.FindByNameAsync("elena@uclm.es").Result == null) {
                Cliente user = new Cliente("1", "Elena", "Navarro Martínez", "elena@uclm.es", "Calle Mayor 3, Albacete");
                user.EmailConfirmed = true;

                var result = userManager.CreateAsync(user, "Password1234%");
                result.Wait();

                if (result.IsCompletedSuccessfully) {
                    //administrator role
                    userManager.AddToRoleAsync(user, roles[0]).Wait();
                }
            }


            if (userManager.FindByNameAsync("peter@uclm.es").Result == null) {
                //A customer class has been defined because it has different attributes (purchase, rental, etc.)
                Cliente user = new Cliente("3", "Peter", "Jackson", "peter@uclm.es", "Calle Mayor 12, Albacete");
                user.EmailConfirmed = true;

                var result = userManager.CreateAsync(user, "OtherPass12$");

                result.Wait();

                if (result.IsCompletedSuccessfully) {
                    //customer role
                    userManager.AddToRoleAsync(user, roles[2]).Wait();

                }
            }

        }

        public static void SeedAccesorios(ApplicationDbContext dbcontext) {

            if (dbcontext.Accesorios.FirstOrDefault(a => a.Nombre == "Boquilla pfa") == null) {
                Accesorio accesorio = new Accesorio(
                    "Boquilla pfa",
                    CategoriaAccesorio.Boquillas,
                    "Resina",
                    20,
                    8.50m);

                dbcontext.Accesorios.Add(accesorio);
            }

            if (dbcontext.Accesorios.FirstOrDefault(a => a.Nombre == "Allen") == null) {
                Accesorio accesorio = new Accesorio(
                    "Allen",
                    CategoriaAccesorio.Herramientas,
                    "Universal",
                    10,
                    25.00m);

                dbcontext.Accesorios.Add(accesorio);
            }

            if (dbcontext.Accesorios.FirstOrDefault(a => a.Nombre == "LimpiaFull") == null) {
                Accesorio accesorio = new Accesorio(
                    "LimpiaFull",
                    CategoriaAccesorio.KitsLimpieza,
                    "Universal",
                    15,
                    18.00m);

                dbcontext.Accesorios.Add(accesorio);
            }

            dbcontext.SaveChanges();
        }

        public static void SeedCompraAccesorios(ApplicationDbContext dbcontext, Cliente elena, Cliente peter) {
            if (dbcontext.CompraAccesorioss.FirstOrDefault(c => c.Id == 1) == null) {

                var boquilla = dbcontext.Accesorios.FirstOrDefault(a => a.Nombre == "Boquilla pfa");
                var allen = dbcontext.Accesorios.FirstOrDefault(a => a.Nombre == "Allen");
                var limpieza = dbcontext.Accesorios.FirstOrDefault(a => a.Nombre == "LimpiaFull");

                if (boquilla == null || allen == null || limpieza == null) {
                    return;
                }

                // Compra 1, de Elena: 2 x 8,50 + 1 x 18,00 = 35,00
                CompraAccesorios compra1 = new CompraAccesorios("Elena", "Navarro Martínez", "Calle Mayor 3, Albacete", "600123456", MetodoPago.TarjetaCredito, elena);
                compra1.Lineas.Add(new LineaCompraAccesorio(2, boquilla.Precio, 2 * boquilla.Precio, boquilla, compra1));
                compra1.Lineas.Add(new LineaCompraAccesorio(1, limpieza.Precio, 1 * limpieza.Precio, limpieza, compra1));
                compra1.PrecioTotal = compra1.Lineas.Sum(l => l.Subtotal);
                dbcontext.CompraAccesorioss.Add(compra1);
                dbcontext.SaveChanges();

                // Compra 2, de Peter: 1 x 25,00 + 2 x 18,00 = 61,00
                CompraAccesorios compra2 = new CompraAccesorios("Peter", "Jackson", "Calle Mayor 12, Albacete", "611222333", MetodoPago.PayPal, peter);
                compra2.Lineas.Add(new LineaCompraAccesorio(1, allen.Precio, 1 * allen.Precio, allen, compra2));
                compra2.Lineas.Add(new LineaCompraAccesorio(2, limpieza.Precio, 2 * limpieza.Precio, limpieza, compra2));
                compra2.PrecioTotal = compra2.Lineas.Sum(l => l.Subtotal);
                dbcontext.CompraAccesorioss.Add(compra2);
                dbcontext.SaveChanges();

                // Compra 3, de Elena: 3 x 8,50 + 2 x 25,00 = 75,50
                CompraAccesorios compra3 = new CompraAccesorios("Elena", "Navarro Martínez", "Calle Mayor 3, Albacete", "600123456", MetodoPago.Bizum, elena);
                compra3.Lineas.Add(new LineaCompraAccesorio(3, boquilla.Precio, 3 * boquilla.Precio, boquilla, compra3));
                compra3.Lineas.Add(new LineaCompraAccesorio(2, allen.Precio, 2 * allen.Precio, allen, compra3));
                compra3.PrecioTotal = compra3.Lineas.Sum(l => l.Subtotal);
                dbcontext.CompraAccesorioss.Add(compra3);
                dbcontext.SaveChanges();
            }
        }

        public static void SeedCompraModelo3D(ApplicationDbContext dbcontext, Cliente elena, Cliente peter) {
            if (dbcontext.CompraModelo3Ds.FirstOrDefault(c => c.Id == 1) == null) {

                var dragon = dbcontext.Modelos3Ds.FirstOrDefault(m => m.Nombre == "Dragon articulado");
                var torre = dbcontext.Modelos3Ds.FirstOrDefault(m => m.Nombre == "Torre de Pisa figura");
                var ajedrez = dbcontext.Modelos3Ds.FirstOrDefault(m => m.Nombre == "Pack figuras ajedrez");

                if (dragon == null || torre == null || ajedrez == null) {
                    return;
                }

                // Compra 1, de Elena: 2 x 9,99 + 1 x 4,50 = 24,48
                CompraModelo3D compra1 = new CompraModelo3D("Elena", "Navarro Martínez", "elena@uclm.es", "Calle Mayor 3, Albacete", "Modelos para imprimir en casa", MetodoPago.TarjetaCredito, elena);
                compra1.Lineas.Add(new LineaCompraModelo(2, dragon.Precio, 2 * dragon.Precio, dragon, compra1));
                compra1.Lineas.Add(new LineaCompraModelo(1, torre.Precio, 1 * torre.Precio, torre, compra1));
                compra1.PrecioTotal = compra1.Lineas.Sum(l => l.Subtotal);
                dbcontext.CompraModelo3Ds.Add(compra1);
                dbcontext.SaveChanges();

                // Compra 2, de Peter: 1 x 14,90 + 2 x 4,50 = 23,90 (sin descripción, es opcional)
                CompraModelo3D compra2 = new CompraModelo3D("Peter", "Jackson", "peter@uclm.es", "Calle Mayor 12, Albacete", null, MetodoPago.PayPal, peter);
                compra2.Lineas.Add(new LineaCompraModelo(1, ajedrez.Precio, 1 * ajedrez.Precio, ajedrez, compra2));
                compra2.Lineas.Add(new LineaCompraModelo(2, torre.Precio, 2 * torre.Precio, torre, compra2));
                compra2.PrecioTotal = compra2.Lineas.Sum(l => l.Subtotal);
                dbcontext.CompraModelo3Ds.Add(compra2);
                dbcontext.SaveChanges();

                // Compra 3, de Elena: 3 x 9,99 + 1 x 14,90 = 44,87
                CompraModelo3D compra3 = new CompraModelo3D("Elena", "Navarro Martínez", "elena@uclm.es", "Calle Mayor 3, Albacete", "Regalo para un amigo", MetodoPago.Bizum, elena);
                compra3.Lineas.Add(new LineaCompraModelo(3, dragon.Precio, 3 * dragon.Precio, dragon, compra3));
                compra3.Lineas.Add(new LineaCompraModelo(1, ajedrez.Precio, 1 * ajedrez.Precio, ajedrez, compra3));
                compra3.PrecioTotal = compra3.Lineas.Sum(l => l.Subtotal);
                dbcontext.CompraModelo3Ds.Add(compra3);
                dbcontext.SaveChanges();
            }
        }

        public static void SeedImpresoras3D(ApplicationDbContext dbcontext) {

            if (dbcontext.Impresoras3Ds.FirstOrDefault(i => i.Nombre == "HP") == null) {
                Impresora3D impresora = new Impresora3D(
                "HP",
                "HP V2",
                TipoImpresora.Filamento,
                "Impresora de sobremesa, ideal para tener en casa",
                0.25m,
                5.00m);

                dbcontext.Impresoras3Ds.Add(impresora);
            }

            if (dbcontext.Impresoras3Ds.FirstOrDefault(i => i.Nombre == "Lenovo") == null) {
                Impresora3D impresora = new Impresora3D(
                "Lenovo",
                "Lenovo X",
                TipoImpresora.Resina,
                "Impresora de resina de alta precisión",
                0.30m,
                7.50m);

                dbcontext.Impresoras3Ds.Add(impresora);
            }

            if (dbcontext.Impresoras3Ds.FirstOrDefault(i => i.Nombre == "Prink") == null) {
                Impresora3D impresora = new Impresora3D(
                "Prink",
                "Prink MK4",
                TipoImpresora.Polimero,
                "Impresora de gama alta para polímeros técnicos",
                0.35m,
                9.00m);

                dbcontext.Impresoras3Ds.Add(impresora);
            }

            dbcontext.SaveChanges();
        }

        public static void SeedReservaImpresora(ApplicationDbContext dbcontext, Cliente elena, Cliente peter) {
            if (dbcontext.ReservaImpresoras.FirstOrDefault(r => r.Id == 1) == null) {

                var hp = dbcontext.Impresoras3Ds.FirstOrDefault(i => i.Nombre == "HP");
                var lenovo = dbcontext.Impresoras3Ds.FirstOrDefault(i => i.Nombre == "Lenovo");
                var prink = dbcontext.Impresoras3Ds.FirstOrDefault(i => i.Nombre == "Prink");

                if (hp == null || lenovo == null || prink == null) {
                    return;
                }

                // Reserva 1, de Elena: HP 1 hora (5,00) + Lenovo 2 horas (15,00) = 20,00
                ReservaImpresora reserva1 = new ReservaImpresora(DateTime.Now, "Elena", "Navarro Martínez", "Calle Mayor 3, Albacete", 0m, MetodoPago.TarjetaCredito, elena);
                reserva1.Lineas.Add(new LineaReserva(TiempoReserva.UnaHora, 1 * hp.PrecioReserva, reserva1, hp));
                reserva1.Lineas.Add(new LineaReserva(TiempoReserva.DosHoras, 2 * lenovo.PrecioReserva, reserva1, lenovo));
                reserva1.PrecioTotal = reserva1.Lineas.Sum(l => l.PrecioSubtotal);
                dbcontext.ReservaImpresoras.Add(reserva1);
                dbcontext.SaveChanges();

                // Reserva 2, de Peter: Prink 3 horas (27,00) + HP 5 horas (25,00) = 52,00
                ReservaImpresora reserva2 = new ReservaImpresora(DateTime.Now, "Peter", "Jackson", "Calle Mayor 12, Albacete", 0m, MetodoPago.PayPal, peter);
                reserva2.Lineas.Add(new LineaReserva(TiempoReserva.TresHoras, 3 * prink.PrecioReserva, reserva2, prink));
                reserva2.Lineas.Add(new LineaReserva(TiempoReserva.CincoHoras, 5 * hp.PrecioReserva, reserva2, hp));
                reserva2.PrecioTotal = reserva2.Lineas.Sum(l => l.PrecioSubtotal);
                dbcontext.ReservaImpresoras.Add(reserva2);
                dbcontext.SaveChanges();

                // Reserva 3, de Elena: HP 1 día = 24 horas (120,00) + Lenovo 1 hora (7,50) = 127,50
                ReservaImpresora reserva3 = new ReservaImpresora(DateTime.Now, "Elena", "Navarro Martínez", "Calle Mayor 3, Albacete", 0m, MetodoPago.Bizum, elena);
                reserva3.Lineas.Add(new LineaReserva(TiempoReserva.UnDia, 24 * hp.PrecioReserva, reserva3, hp));
                reserva3.Lineas.Add(new LineaReserva(TiempoReserva.UnaHora, 1 * lenovo.PrecioReserva, reserva3, lenovo));
                reserva3.PrecioTotal = reserva3.Lineas.Sum(l => l.PrecioSubtotal);
                dbcontext.ReservaImpresoras.Add(reserva3);
                dbcontext.SaveChanges();
            }
        }

        public static void SeedPiezas3D(ApplicationDbContext dbcontext) {

            if (dbcontext.Piezas3Ds.FirstOrDefault(p => p.Nombre == "Brazo de Dragon") == null) {
                Pieza3D pieza = new Pieza3D(
                    "Brazo de Dragon",
                    45m,
                    CategoriaPieza.MiniaturasYMaquetas);

                dbcontext.Piezas3Ds.Add(pieza);
            }

            if (dbcontext.Piezas3Ds.FirstOrDefault(p => p.Nombre == "Base Torre de Pisa") == null) {
                Pieza3D pieza = new Pieza3D(
                    "Base Torre de Pisa",
                    80m,
                    CategoriaPieza.Decoracion);

                dbcontext.Piezas3Ds.Add(pieza);
            }

            if (dbcontext.Piezas3Ds.FirstOrDefault(p => p.Nombre == "Reina Ajedrez") == null) {
                Pieza3D pieza = new Pieza3D(
                    "Reina Ajedrez",
                    15m,
                    CategoriaPieza.MiniaturasYMaquetas);

                dbcontext.Piezas3Ds.Add(pieza);
            }

            dbcontext.SaveChanges();
        }

        public static void SeedModelos3D(ApplicationDbContext dbContext) {
            // Evita duplicar datos si la aplicación se arranca varias veces
            if (dbContext.LicenciasModelo3Ds.Any()) {
                return;
            }


            dbContext.SaveChanges();   // necesario para que las licencias tengan Id

            var licenciaPersonal = new LicenciaModelo3D("Uso personal", DateTime.Now.AddYears(1));
            var licenciaTemporal = new LicenciaModelo3D("Licencia temporal", DateTime.Now.AddDays(20));

            dbContext.Modelos3Ds.AddRange(
                new Modelo3D { Nombre = "Dragon articulado", Categoria = "Miniaturas", Formato = FormatoModelo3D.STL, Precio = 9.99m, Licencia = licenciaPersonal },
                new Modelo3D { Nombre = "Torre de Pisa figura", Categoria = "Decoracion", Formato = FormatoModelo3D.OBJ, Precio = 4.50m, Licencia = licenciaPersonal },
                new Modelo3D { Nombre = "Pack figuras ajedrez", Categoria = "Miniaturas", Formato = FormatoModelo3D.TresMF, Precio = 14.90m, Licencia = licenciaTemporal }
            );
            dbContext.SaveChanges();
        }

    }
}