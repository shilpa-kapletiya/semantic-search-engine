import type { Metadata } from "next";

import './globals.css';

export const metadata: Metadata = {
  title: "Search Recipes",
  description: "Search application for recipes",
};

export default function RootLayout({
  children,
}: Readonly<{
  children: React.ReactNode;
}>) {
  return (
    <html lang="en">
      <body>
        {children}
      </body>
    </html>
  );
}
