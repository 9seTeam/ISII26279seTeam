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
                var elena = dbContext.Users.OfType<ApplicationUser>().FirstOrDefault(u => u.UserName == "elena@uclm.es");
                var peter = dbContext.Users.OfType<ApplicationUser>().FirstOrDefault(u => u.UserName == "peter@uclm.es");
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
                var elena = dbContext.Users.OfType<ApplicationUser>().FirstOrDefault(u => u.UserName == "elena@uclm.es");
                var peter = dbContext.Users.OfType<ApplicationUser>().FirstOrDefault(u => u.UserName == "peter@uclm.es");
                if (elena == null || peter == null)
                    logger.LogError("An error occurred seeding the CompraAccesorios in the Database: user does not exist");
                else
                    SeedCompraAccesorios(dbContext, elena, peter);
            }
            catch (Exception ex) {
                logger.LogError(ex, "An error occurred seeding the CompraAccesorios in the Database.");
            }

            try {
                var elena = dbContext.Users.OfType<ApplicationUser>().FirstOrDefault(u => u.UserName == "elena@uclm.es");
                var peter = dbContext.Users.OfType<ApplicationUser>().FirstOrDefault(u => u.UserName == "peter@uclm.es");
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
                ApplicationUser user = new ApplicationUser("1", "Elena", "Navarro Martínez", "elena@uclm.es");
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
                ApplicationUser user = new ApplicationUser("3", "Peter", "Jackson", "peter@uclm.es");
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

       public static void SeedCompraAccesorios(ApplicationDbContext dbcontext, ApplicationUser elena, ApplicationUser peter) {
        if (dbcontext.CompraAccesorioss.FirstOrDefault(c => c.Id == 1) == null) {
            
        var boquilla = dbcontext.Accesorios.FirstOrDefault(a => a.Nombre == "Boquilla pfa");
        var allen = dbcontext.Accesorios.FirstOrDefault(a => a.Nombre == "Allen");
        var limpieza = dbcontext.Accesorios.FirstOrDefault(a => a.Nombre == "LimpiaFull");

        if (boquilla == null || allen == null || limpieza == null)
        {
            return;
        }

        CompraAccesorios compra1 = new CompraAccesorios("Elena", "Navarro Martínez", "Calle Mayor 3, Albacete", "600123456", MetodoPago.TarjetaCredito);
        compra1.ClienteId = elena.Id;
        compra1.Lineas.Add(new LineaCompraAccesorio(2, boquilla.Precio, 2 * boquilla.Precio) { AccesorioId = boquilla.Id });
        compra1.Lineas.Add(new LineaCompraAccesorio(1, limpieza.Precio, 1 * limpieza.Precio) { AccesorioId = limpieza.Id });
        compra1.PrecioTotal = compra1.Lineas.Sum(l => l.Subtotal);
        dbcontext.CompraAccesorioss.Add(compra1);
        dbcontext.SaveChanges();

        CompraAccesorios compra2 = new CompraAccesorios("Peter", "Jackson", "Calle Mayor 12, Albacete", "611222333", MetodoPago.PayPal);
        compra2.ClienteId = peter.Id;
        compra2.Lineas.Add(new LineaCompraAccesorio(1, allen.Precio, 1 * allen.Precio) { AccesorioId = allen.Id });
        compra2.Lineas.Add(new LineaCompraAccesorio(2, limpieza.Precio, 2 * limpieza.Precio) { AccesorioId = limpieza.Id });
        compra2.PrecioTotal = compra2.Lineas.Sum(l => l.Subtotal);
        dbcontext.CompraAccesorioss.Add(compra2);
        dbcontext.SaveChanges();

        CompraAccesorios compra3 = new CompraAccesorios("Elena", "Navarro Martínez", "Calle Mayor 3, Albacete", "600123456", MetodoPago.Bizum);
        compra3.ClienteId = elena.Id;
        compra3.Lineas.Add(new LineaCompraAccesorio(3, boquilla.Precio, 3 * boquilla.Precio) { AccesorioId = boquilla.Id });
        compra3.Lineas.Add(new LineaCompraAccesorio(2, allen.Precio, 2 * allen.Precio) { AccesorioId = allen.Id });
        compra3.PrecioTotal = compra3.Lineas.Sum(l => l.Subtotal);
        dbcontext.CompraAccesorioss.Add(compra3);
        dbcontext.SaveChanges();
    }
}

        public static void SeedCompraModelo3D(ApplicationDbContext dbcontext, ApplicationUser elena, ApplicationUser peter) {
            if (dbcontext.CompraModelo3Ds.FirstOrDefault(c => c.Id == 1) == null) {

                var dragon = dbcontext.Modelos3Ds.FirstOrDefault(m => m.Nombre == "Dragon articulado");
                var torre = dbcontext.Modelos3Ds.FirstOrDefault(m => m.Nombre == "Torre de Pisa figura");
                var ajedrez = dbcontext.Modelos3Ds.FirstOrDefault(m => m.Nombre == "Pack figuras ajedrez");

                if (dragon == null || torre == null || ajedrez == null) {
                    return;
                }

                CompraModelo3D compra1 = new CompraModelo3D("Elena", "Navarro Martínez", "elena@uclm.es", "Calle Mayor 3, Albacete", "Modelos para imprimir en casa", MetodoPago.TarjetaCredito);
                compra1.ClienteId = elena.Id;
                compra1.Lineas.Add(new LineaCompraModelo(2, dragon.Precio, 2 * dragon.Precio) { Modelo3DId = dragon.Id });
                compra1.Lineas.Add(new LineaCompraModelo(1, torre.Precio, 1 * torre.Precio) { Modelo3DId = torre.Id });
                compra1.PrecioTotal = compra1.Lineas.Sum(l => l.Subtotal);
                dbcontext.CompraModelo3Ds.Add(compra1);
                dbcontext.SaveChanges();

                CompraModelo3D compra2 = new CompraModelo3D("Peter", "Jackson", "peter@uclm.es", "Calle Mayor 12, Albacete", null, MetodoPago.PayPal);
                compra2.ClienteId = peter.Id;
                compra2.Lineas.Add(new LineaCompraModelo(1, ajedrez.Precio, 1 * ajedrez.Precio) { Modelo3DId = ajedrez.Id });
                compra2.Lineas.Add(new LineaCompraModelo(2, torre.Precio, 2 * torre.Precio) { Modelo3DId = torre.Id });
                compra2.PrecioTotal = compra2.Lineas.Sum(l => l.Subtotal);
                dbcontext.CompraModelo3Ds.Add(compra2);
                dbcontext.SaveChanges();

                CompraModelo3D compra3 = new CompraModelo3D("Elena", "Navarro Martínez", "elena@uclm.es", "Calle Mayor 3, Albacete", "Regalo para un amigo", MetodoPago.Bizum);
                compra3.ClienteId = elena.Id;
                compra3.Lineas.Add(new LineaCompraModelo(3, dragon.Precio, 3 * dragon.Precio) { Modelo3DId = dragon.Id });
                compra3.Lineas.Add(new LineaCompraModelo(1, ajedrez.Precio, 1 * ajedrez.Precio) { Modelo3DId = ajedrez.Id });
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
        public static void SeedReservaImpresora(ApplicationDbContext dbcontext, ApplicationUser elena, ApplicationUser peter) {
            if (dbcontext.ReservaImpresoras.FirstOrDefault(r => r.Id == 1) == null) {

                var hp = dbcontext.Impresoras3Ds.FirstOrDefault(i => i.Nombre == "HP");
                var lenovo = dbcontext.Impresoras3Ds.FirstOrDefault(i => i.Nombre == "Lenovo");
                var prink = dbcontext.Impresoras3Ds.FirstOrDefault(i => i.Nombre == "Prink");

                if (hp == null || lenovo == null || prink == null) {
                    return;
                }

                
                ReservaImpresora reserva1 = new ReservaImpresora(DateTime.Now, "Elena", "Navarro Martínez", "Calle Mayor 3, Albacete", 0m, MetodoPago.TarjetaCredito);
                reserva1.ClienteId = elena.Id;
                reserva1.Lineas.Add(new LineaReserva(TiempoReserva.UnaHora, 1 * hp.PrecioReserva) { ImpresoraId = hp.Id });
                reserva1.Lineas.Add(new LineaReserva(TiempoReserva.DosHoras, 2 * lenovo.PrecioReserva) { ImpresoraId = lenovo.Id });
                reserva1.PrecioTotal = reserva1.Lineas.Sum(l => l.PrecioSubtotal);
                dbcontext.ReservaImpresoras.Add(reserva1);
                dbcontext.SaveChanges();

                
                ReservaImpresora reserva2 = new ReservaImpresora(DateTime.Now, "Peter", "Jackson", "Calle Mayor 12, Albacete", 0m, MetodoPago.PayPal);
                reserva2.ClienteId = peter.Id;
                reserva2.Lineas.Add(new LineaReserva(TiempoReserva.TresHoras, 3 * prink.PrecioReserva) { ImpresoraId = prink.Id });
                reserva2.Lineas.Add(new LineaReserva(TiempoReserva.CincoHoras, 5 * hp.PrecioReserva) { ImpresoraId = hp.Id });
                reserva2.PrecioTotal = reserva2.Lineas.Sum(l => l.PrecioSubtotal);
                dbcontext.ReservaImpresoras.Add(reserva2);
                dbcontext.SaveChanges();

            
                ReservaImpresora reserva3 = new ReservaImpresora(DateTime.Now, "Elena", "Navarro Martínez", "Calle Mayor 3, Albacete", 0m, MetodoPago.Bizum);
                reserva3.ClienteId = elena.Id;
                reserva3.Lineas.Add(new LineaReserva(TiempoReserva.UnDia, 24 * hp.PrecioReserva) { ImpresoraId = hp.Id });
                reserva3.Lineas.Add(new LineaReserva(TiempoReserva.UnaHora, 1 * lenovo.PrecioReserva) { ImpresoraId = lenovo.Id });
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