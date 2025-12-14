
class Matrix {
  constructor(matrix) {
    this.matrix = matrix
  }

  get rows() {

    let rows = []

    this.matrix.split('\n').forEach(r => {
      rows.push(r.split(' ').map(s => parseInt(s)))
    })

    return rows
  }

  get columns() {
    let columns = []

    let rows = this.matrix.split('\n')

    for (let i = 0; i < rows[0].split(' ').length; i++) {
      
      let col = rows.map(r => {
        return parseInt(r.split(' ')[i])
      })

      columns.push(col)
    }
    return columns
  }
}


let o = new Matrix('1 2 3 4\n5 6 7 8\n9 8 7 6')
//   console.log(o.columns[0])
//   console.log(o.columns[1])
console.log('columnas: ')
console.log(o.columns)
console.log('columna 3: ')
console.log(o.columns[3])