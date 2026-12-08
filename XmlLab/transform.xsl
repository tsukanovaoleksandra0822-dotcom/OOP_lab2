<?xml version="1.0" encoding="UTF-8"?>
<xsl:stylesheet version="1.0" xmlns:xsl="http://www.w3.org/1999/XSL/Transform">
  <xsl:output method="html" encoding="UTF-8" indent="yes"/>
  <xsl:template match="/">
    <html>
      <head>
        <title>Кафедральна бібліотека</title>
        <style>
          body { font-family: Arial, sans-serif; margin: 20px; }
          h1 { color: #2c3e50; }
          h2 { color: #34495e; border-bottom: 2px solid #3498db; padding-bottom: 5px; }
          table { border-collapse: collapse; width: 100%; margin: 15px 0; }
          th, td { border: 1px solid #bdc3c7; padding: 8px; text-align: left; }
          th { background-color: #3498db; color: white; }
          tr:nth-child(even) { background-color: #ecf0f1; }
        </style>
      </head>
      <body>
        <h1>Кафедральна бібліотека</h1>
        <p>Розташування: <xsl:value-of select="library/@location"/></p>
        <p>Заснована: <xsl:value-of select="library/@founded"/></p>

        <h2>Книги</h2>
        <table>
          <tr>
            <th>ID</th><th>Категорія</th><th>Рік</th>
            <th>Автор</th><th>Назва</th><th>Анотація</th><th>Кваліфікація</th>
          </tr>
          <xsl:for-each select="library/book">
            <tr>
              <td><xsl:value-of select="@id"/></td>
              <td><xsl:value-of select="@category"/></td>
              <td><xsl:value-of select="@year"/></td>
              <td><xsl:value-of select="author"/></td>
              <td><xsl:value-of select="title"/></td>
              <td><xsl:value-of select="annotation"/></td>
              <td><xsl:value-of select="qualification"/></td>
            </tr>
          </xsl:for-each>
        </table>

        <h2>Читачі</h2>
        <table>
          <tr>
            <th>ID</th><th>Ім'я</th><th>Факультет</th><th>Кафедра</th><th>Посада</th>
          </tr>
          <xsl:for-each select="library/reader">
            <tr>
              <td><xsl:value-of select="@id"/></td>
              <td><xsl:value-of select="name"/></td>
              <td><xsl:value-of select="@faculty"/></td>
              <td><xsl:value-of select="@department"/></td>
              <td><xsl:value-of select="@position"/></td>
            </tr>
          </xsl:for-each>
        </table>
      </body>
    </html>
  </xsl:template>
</xsl:stylesheet>