//
//	This file was generated with ANGLR compiler
//
using System;
using System.Runtime.Serialization;
using System.Collections.Generic;

using Anglr.Parser.Core;
using Anglr.Parser.SyntaxTree;
using Anglr.Parser.Walker;
namespace Csharp.Parser
{
	//
	// class associated with syntax rule let-clause
	//

	[DataContract]
	public class	let_clause : SyntaxTreeBase
	{
		#region enumerated production(s) of syntax rule let-clause
		public enum production_kind : ushort	// enumerated production(s) of syntax rule let-clause
		{
			g_let_clause_1 = 1,	// let identifier '=' expression

		};
		#endregion
		#region production markers associated with the syntax rule let-clause

		// markers associated with production: let-clause -> let identifier '=' expression

		public enum production_marker_1 : ushort
		{
			m_identifier,
			m_expression,
			final
		};
		#endregion
		#region Constructors and destructors associated with the syntax rule let-clause

		// Constructor declaration(s) associated with production(s) of syntax rule let-clause

		//
		// Constructor associated with the following production(s)
		// let-clause -> let identifier '=' expression

		//

		public let_clause (SyntaxTreeToken p_token, identifier p_identifier, SyntaxTreeToken p_token_1, expression p_expression) : base ((uint) ProductionID._let_clause_ID, (uint) production_kind.g_let_clause_1)
		{
			++g_counter;
			_init ();
			children = (SyntaxTreeBase []) Array.CreateInstance (typeof (SyntaxTreeBase), 4);
			children[0] = m_let = p_token;
			children[1] = m_identifier = p_identifier;
			children[2] = m_equ_op = p_token_1;
			children[3] = m_expression = p_expression;
		}

		public let_clause () { }

		// Copy constructor

		public let_clause (let_clause p_let_clause) : base (p_let_clause.id, p_let_clause.kind)
		{
			++g_counter;
			_init ();
			appInfo = p_let_clause.appInfo;
			switch ((production_kind) p_let_clause.kind)
			{
				case production_kind.g_let_clause_1:
					children = (SyntaxTreeBase []) Array.CreateInstance (typeof (SyntaxTreeBase), 4);
					if ((children [0] = m_let = (p_let_clause.m_let != null) ? new SyntaxTreeToken (p_let_clause.m_let) : null) != null) m_let.parent = this;
					if ((children [1] = m_identifier = (p_let_clause.m_identifier != null) ? new identifier (p_let_clause.m_identifier) : null) != null) m_identifier.parent = this;
					if ((children [2] = m_equ_op = (p_let_clause.m_equ_op != null) ? new SyntaxTreeToken (p_let_clause.m_equ_op) : null) != null) m_equ_op.parent = this;
					if ((children [3] = m_expression = (p_let_clause.m_expression != null) ? new expression (p_let_clause.m_expression) : null) != null) m_expression.parent = this;
					break;
				default:
				{
					string[] args = new string[] { "let_clause" };
					throw new SyntaxTreeError (SyntaxTreeError.InvalidKindError, args);
				}
			}
		}

		// Clone node - wrapper of copy constructor

		public override SyntaxTreeBase Clone () { return (SyntaxTreeBase) new let_clause (this); }

		// Destructor

		public new void Dispose ()
		{
			base.Dispose ();
			--g_counter;

			m_let?.Dispose ();
			m_identifier?.Dispose ();
			m_equ_op?.Dispose ();
			m_expression?.Dispose ();

			_init ();
		}
		#endregion
		#region Content changing and inclusion checking methods associated with the syntax rule let-clause

		// Content changing function(s) associated with production(s) of syntax rule let-clause

		//
		// Content changing function associated with following production(s)
		// let-clause -> let identifier '=' expression

		//

		public void change(SyntaxTreeToken p_token, identifier p_identifier, SyntaxTreeToken p_token_1, expression p_expression)
		{
			_init ();
			this.kind = (uint) production_kind.g_let_clause_1;
			children = (SyntaxTreeBase []) Array.CreateInstance (typeof (SyntaxTreeBase), 4);
			children [0] = m_let = p_token;
			children [1] = m_identifier = p_identifier;
			children [2] = m_equ_op = p_token_1;
			children [3] = m_expression = p_expression;
			reparent (parent);
		}

		//
		// check if node 'element' is included within syntax tree associated with syntax rule let-clause
		//

		public new bool checkInclusion (SyntaxTreeBase element)
		{
			return
				(element == this) ||
				(m_let != null) && m_let.checkInclusion (element) ||
				(m_identifier != null) && m_identifier.checkInclusion (element) ||
				(m_equ_op != null) && m_equ_op.checkInclusion (element) ||
				(m_expression != null) && m_expression.checkInclusion (element) ||
				false;
		}
		#endregion
		#region Syntax tree emit methods associated with the syntax rule let-clause

		//
		// emit production tree node associated with any production of syntax rule let-clause
		//

		public override string Emit (int depth)
		{
			string s = "";
			if (depth != 0)
			switch ((production_kind) kind)
			{
				case production_kind.g_let_clause_1:
					// emit syntax tree node associated with production
					// let-clause: let identifier '=' expression

					s += m_let.Emit (depth - 1);
					s += " ";
					s += m_identifier.Emit (depth - 1);
					s += " ";
					s += m_equ_op.Emit (depth - 1);
					s += " ";
					s += m_expression.Emit (depth - 1);
				break;
			}
			return s.Trim ();
		}

		//
		// emit production tree node associated with any production of syntax rule let-clause
		//

		public override string EmitProductionTree (int depth)
		{
			string s = "let_clause (";
			if (depth != 0)
				switch ((production_kind) kind)
				{
				case production_kind.g_let_clause_1:
					// emit syntax tree node associated with production
					// let-clause: let identifier '=' expression

					s += "let";
					s += ' ';
					s += m_identifier.EmitProductionTree (depth - 1);
					s += ' ';
					s += "equ_op";
					s += ' ';
					s += m_expression.EmitProductionTree (depth - 1);
				break;
			}
			s += ")";
			return s;
		}
		#endregion
		#region Syntax tree traversal,  reperrent, init and iterator methods associated with the syntax rule let-clause

		//
		// traverse sub-tree rooted in this node using selected syntax tree walker
		//

		public override void InvokeTraverse (SyntaxTreeWalkerCore syntaxTreeWalker) => ((SyntaxTreeWalker) syntaxTreeWalker).Traverse (this);
		public override void InvokeTraverseCommon (SyntaxTreeWalkerCore syntaxTreeWalker) => ((SyntaxTreeWalker) syntaxTreeWalker).TraverseCommon (this);

		//
		// traverse syntax tree node associated with any production of syntax rule let-clause with specified delegate
		//

		public override void Visit (Func<SyntaxTreeCallbackReason, int, SyntaxTreeBase, object, bool> visitor, object appData)
		{
			let_clause.production_kind kind = (let_clause.production_kind) this.kind;
			if (visitor (SyntaxTreeCallbackReason.TraversalPrologueCallbackReason, (int) kind, this, appData))
			switch (kind)
			{
				case let_clause.production_kind.g_let_clause_1:
					// traverse syntax tree node associated with production
					// let-clause: let identifier '=' expression

						m_let.Visit (visitor, appData);
						m_identifier.Visit (visitor, appData);
						m_equ_op.Visit (visitor, appData);
						m_expression.Visit (visitor, appData);
				break;
			}
			visitor (SyntaxTreeCallbackReason.TraversalEpilogueCallbackReason, (int) kind, this, appData);
		}

		// reparent sub-tree

		public override void reparent (SyntaxTreeBase parent)
		{
			this.parent = parent;

			m_let?.reparent (this);
			m_identifier?.reparent (this);
			m_equ_op?.reparent (this);
			m_expression?.reparent (this);
		}

		//
		// initialize object associated with syntax rule let-clause
		//

		public void _init ()
		{
			m_let = null;
			m_identifier = null;
			m_equ_op = null;
			m_expression = null;
		}
		#endregion
		#region Fields and properties associated with the syntax rule let-clause

		// counter of all nodes associated with syntax rule let-clause
		public static int g_counter;

		// objects associated with terminal and non-terminal symbols within production(s) of syntax rule let-clause
		[DataMember (Name = "m_let")] public SyntaxTreeToken m_let { get; private set; }
		[DataMember (Name = "m_identifier")] public identifier m_identifier { get; private set; }
		[DataMember (Name = "m_equ_op")] public SyntaxTreeToken m_equ_op { get; private set; }
		[DataMember (Name = "m_expression")] public expression m_expression { get; private set; }
		#endregion

	};

	public partial class SyntaxTreeWalker
	{
		#region delegates and events associated with the syntax rule let-clause

		// delegate function (callback) prototype associated with syntax rule let-clause
		public delegate bool let_clause_Callback (SyntaxTreeCallbackReason reason, let_clause.production_kind kind, let_clause p_let_clause);

		// event associated with syntax rule let-clause
		public event let_clause_Callback let_clause_Event;

		// event trigger associated with syntax rule let-clause
		public bool Raise_let_clause_Event (SyntaxTreeCallbackReason reason, let_clause.production_kind kind, let_clause p_let_clause)
		{
			bool? status = let_clause_Event?.Invoke (reason, kind, p_let_clause);
			return (status == null) || status.Value;
		}
		#endregion
		#region syntax tree traversal methods associated with the syntax rule let-clause
		//
		// traverse syntax tree node associated with any production of syntax rule let-clause
		//

		public void Traverse (let_clause p_let_clause)
		{
			if (p_let_clause.isLocked())
				return;
			p_let_clause.dolock();
			let_clause.production_kind kind = (let_clause.production_kind) p_let_clause.kind;
			p_let_clause.turn_reset ();
			if (Raise_let_clause_Event (SyntaxTreeCallbackReason.TraversalPrologueCallbackReason, kind, p_let_clause))
			switch (kind)
			{
				case let_clause.production_kind.g_let_clause_1:
					// traverse syntax tree node associated with production
					// let-clause: let identifier '=' expression

					if (Raise_let_clause_Event (SyntaxTreeCallbackReason.TraversalMidTermCallbackReason, kind, p_let_clause))
						Traverse (p_let_clause.m_identifier);
					p_let_clause.turn_inc ();
					if (Raise_let_clause_Event (SyntaxTreeCallbackReason.TraversalMidTermCallbackReason, kind, p_let_clause))
						Traverse (p_let_clause.m_expression);
					p_let_clause.turn_inc ();
					Raise_let_clause_Event (SyntaxTreeCallbackReason.TraversalMidTermCallbackReason, kind, p_let_clause);
				break;
			}
			Raise_let_clause_Event (SyntaxTreeCallbackReason.TraversalEpilogueCallbackReason, kind, p_let_clause);
			p_let_clause.unlock();
		}

		//
		// traverse syntax tree node associated with any production of syntax rule let-clause
		//

		public void TraverseCommon (let_clause p_let_clause)
		{
			let_clause.production_kind kind = (let_clause.production_kind) p_let_clause.kind;
			if (Raise_Common_Event (SyntaxTreeCallbackReason.TraversalPrologueCallbackReason, (int) kind, p_let_clause))
			switch (kind)
			{
				case let_clause.production_kind.g_let_clause_1:
					// traverse syntax tree node associated with production
					// let-clause: let identifier '=' expression

						TraverseCommon (p_let_clause.m_let);
						TraverseCommon (p_let_clause.m_identifier);
						TraverseCommon (p_let_clause.m_equ_op);
						TraverseCommon (p_let_clause.m_expression);
				break;
			}
			Raise_Common_Event (SyntaxTreeCallbackReason.TraversalEpilogueCallbackReason, (int) kind, p_let_clause);
		}
	};
		#endregion

	public partial class SyntaxTreeBuilder : SyntaxTreeWalker
	{
		#region syntax tree builder methods associated with the syntax rule let-clause

		//
		// create syntax tree node associated with production
		// let-clause: let identifier '=' expression

		//

		public let_clause let_clause_1 (SyntaxTreeToken p_token, identifier p_identifier, SyntaxTreeToken p_token_1, expression p_expression)
		{
			let_clause p_let_clause_ref = new let_clause(p_token, p_identifier, p_token_1, p_expression);
			p_token.parent = p_let_clause_ref;
			p_identifier.parent = p_let_clause_ref;
			p_token_1.parent = p_let_clause_ref;
			p_expression.parent = p_let_clause_ref;
			Raise_let_clause_Event (SyntaxTreeCallbackReason.BuilderCallbackReason, let_clause.production_kind.g_let_clause_1, p_let_clause_ref);
			return p_let_clause_ref;
		}
		#endregion
	};
}
