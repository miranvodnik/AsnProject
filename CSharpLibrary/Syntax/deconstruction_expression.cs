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
	// class associated with syntax rule deconstruction-expression
	//

	[DataContract]
	public class	deconstruction_expression : SyntaxTreeBase
	{
		#region enumerated production(s) of syntax rule deconstruction-expression
		public enum production_kind : ushort	// enumerated production(s) of syntax rule deconstruction-expression
		{
			g_deconstruction_expression_1 = 1,	// var deconstruction-tuple

		};
		#endregion
		#region production markers associated with the syntax rule deconstruction-expression

		// markers associated with production: deconstruction-expression -> var deconstruction-tuple

		public enum production_marker_1 : ushort
		{
			m_deconstruction_tuple,
			final
		};
		#endregion
		#region Constructors and destructors associated with the syntax rule deconstruction-expression

		// Constructor declaration(s) associated with production(s) of syntax rule deconstruction-expression

		//
		// Constructor associated with the following production(s)
		// deconstruction-expression -> var deconstruction-tuple

		//

		public deconstruction_expression (SyntaxTreeToken p_token, deconstruction_tuple p_deconstruction_tuple) : base ((uint) ProductionID._deconstruction_expression_ID, (uint) production_kind.g_deconstruction_expression_1)
		{
			++g_counter;
			_init ();
			children = (SyntaxTreeBase []) Array.CreateInstance (typeof (SyntaxTreeBase), 2);
			children[0] = m_var = p_token;
			children[1] = m_deconstruction_tuple = p_deconstruction_tuple;
		}

		public deconstruction_expression () { }

		// Copy constructor

		public deconstruction_expression (deconstruction_expression p_deconstruction_expression) : base (p_deconstruction_expression.id, p_deconstruction_expression.kind)
		{
			++g_counter;
			_init ();
			appInfo = p_deconstruction_expression.appInfo;
			switch ((production_kind) p_deconstruction_expression.kind)
			{
				case production_kind.g_deconstruction_expression_1:
					children = (SyntaxTreeBase []) Array.CreateInstance (typeof (SyntaxTreeBase), 2);
					if ((children [0] = m_var = (p_deconstruction_expression.m_var != null) ? new SyntaxTreeToken (p_deconstruction_expression.m_var) : null) != null) m_var.parent = this;
					if ((children [1] = m_deconstruction_tuple = (p_deconstruction_expression.m_deconstruction_tuple != null) ? new deconstruction_tuple (p_deconstruction_expression.m_deconstruction_tuple) : null) != null) m_deconstruction_tuple.parent = this;
					break;
				default:
				{
					string[] args = new string[] { "deconstruction_expression" };
					throw new SyntaxTreeError (SyntaxTreeError.InvalidKindError, args);
				}
			}
		}

		// Clone node - wrapper of copy constructor

		public override SyntaxTreeBase Clone () { return (SyntaxTreeBase) new deconstruction_expression (this); }

		// Destructor

		public new void Dispose ()
		{
			base.Dispose ();
			--g_counter;

			m_var?.Dispose ();
			m_deconstruction_tuple?.Dispose ();

			_init ();
		}
		#endregion
		#region Content changing and inclusion checking methods associated with the syntax rule deconstruction-expression

		// Content changing function(s) associated with production(s) of syntax rule deconstruction-expression

		//
		// Content changing function associated with following production(s)
		// deconstruction-expression -> var deconstruction-tuple

		//

		public void change(SyntaxTreeToken p_token, deconstruction_tuple p_deconstruction_tuple)
		{
			_init ();
			this.kind = (uint) production_kind.g_deconstruction_expression_1;
			children = (SyntaxTreeBase []) Array.CreateInstance (typeof (SyntaxTreeBase), 2);
			children [0] = m_var = p_token;
			children [1] = m_deconstruction_tuple = p_deconstruction_tuple;
			reparent (parent);
		}

		//
		// check if node 'element' is included within syntax tree associated with syntax rule deconstruction-expression
		//

		public new bool checkInclusion (SyntaxTreeBase element)
		{
			return
				(element == this) ||
				(m_var != null) && m_var.checkInclusion (element) ||
				(m_deconstruction_tuple != null) && m_deconstruction_tuple.checkInclusion (element) ||
				false;
		}
		#endregion
		#region Syntax tree emit methods associated with the syntax rule deconstruction-expression

		//
		// emit production tree node associated with any production of syntax rule deconstruction-expression
		//

		public override string Emit (int depth)
		{
			string s = "";
			if (depth != 0)
			switch ((production_kind) kind)
			{
				case production_kind.g_deconstruction_expression_1:
					// emit syntax tree node associated with production
					// deconstruction-expression: var deconstruction-tuple

					s += m_var.Emit (depth - 1);
					s += " ";
					s += m_deconstruction_tuple.Emit (depth - 1);
				break;
			}
			return s.Trim ();
		}

		//
		// emit production tree node associated with any production of syntax rule deconstruction-expression
		//

		public override string EmitProductionTree (int depth)
		{
			string s = "deconstruction_expression (";
			if (depth != 0)
				switch ((production_kind) kind)
				{
				case production_kind.g_deconstruction_expression_1:
					// emit syntax tree node associated with production
					// deconstruction-expression: var deconstruction-tuple

					s += "var";
					s += ' ';
					s += m_deconstruction_tuple.EmitProductionTree (depth - 1);
				break;
			}
			s += ")";
			return s;
		}
		#endregion
		#region Syntax tree traversal,  reperrent, init and iterator methods associated with the syntax rule deconstruction-expression

		//
		// traverse sub-tree rooted in this node using selected syntax tree walker
		//

		public override void InvokeTraverse (SyntaxTreeWalkerCore syntaxTreeWalker) => ((SyntaxTreeWalker) syntaxTreeWalker).Traverse (this);
		public override void InvokeTraverseCommon (SyntaxTreeWalkerCore syntaxTreeWalker) => ((SyntaxTreeWalker) syntaxTreeWalker).TraverseCommon (this);

		//
		// traverse syntax tree node associated with any production of syntax rule deconstruction-expression with specified delegate
		//

		public override void Visit (Func<SyntaxTreeCallbackReason, int, SyntaxTreeBase, object, bool> visitor, object appData)
		{
			deconstruction_expression.production_kind kind = (deconstruction_expression.production_kind) this.kind;
			if (visitor (SyntaxTreeCallbackReason.TraversalPrologueCallbackReason, (int) kind, this, appData))
			switch (kind)
			{
				case deconstruction_expression.production_kind.g_deconstruction_expression_1:
					// traverse syntax tree node associated with production
					// deconstruction-expression: var deconstruction-tuple

						m_var.Visit (visitor, appData);
						m_deconstruction_tuple.Visit (visitor, appData);
				break;
			}
			visitor (SyntaxTreeCallbackReason.TraversalEpilogueCallbackReason, (int) kind, this, appData);
		}

		// reparent sub-tree

		public override void reparent (SyntaxTreeBase parent)
		{
			this.parent = parent;

			m_var?.reparent (this);
			m_deconstruction_tuple?.reparent (this);
		}

		//
		// initialize object associated with syntax rule deconstruction-expression
		//

		public void _init ()
		{
			m_var = null;
			m_deconstruction_tuple = null;
		}
		#endregion
		#region Fields and properties associated with the syntax rule deconstruction-expression

		// counter of all nodes associated with syntax rule deconstruction-expression
		public static int g_counter;

		// objects associated with terminal and non-terminal symbols within production(s) of syntax rule deconstruction-expression
		[DataMember (Name = "m_var")] public SyntaxTreeToken m_var { get; private set; }
		[DataMember (Name = "m_deconstruction_tuple")] public deconstruction_tuple m_deconstruction_tuple { get; private set; }
		#endregion

	};

	public partial class SyntaxTreeWalker
	{
		#region delegates and events associated with the syntax rule deconstruction-expression

		// delegate function (callback) prototype associated with syntax rule deconstruction-expression
		public delegate bool deconstruction_expression_Callback (SyntaxTreeCallbackReason reason, deconstruction_expression.production_kind kind, deconstruction_expression p_deconstruction_expression);

		// event associated with syntax rule deconstruction-expression
		public event deconstruction_expression_Callback deconstruction_expression_Event;

		// event trigger associated with syntax rule deconstruction-expression
		public bool Raise_deconstruction_expression_Event (SyntaxTreeCallbackReason reason, deconstruction_expression.production_kind kind, deconstruction_expression p_deconstruction_expression)
		{
			bool? status = deconstruction_expression_Event?.Invoke (reason, kind, p_deconstruction_expression);
			return (status == null) || status.Value;
		}
		#endregion
		#region syntax tree traversal methods associated with the syntax rule deconstruction-expression
		//
		// traverse syntax tree node associated with any production of syntax rule deconstruction-expression
		//

		public void Traverse (deconstruction_expression p_deconstruction_expression)
		{
			if (p_deconstruction_expression.isLocked())
				return;
			p_deconstruction_expression.dolock();
			deconstruction_expression.production_kind kind = (deconstruction_expression.production_kind) p_deconstruction_expression.kind;
			p_deconstruction_expression.turn_reset ();
			if (Raise_deconstruction_expression_Event (SyntaxTreeCallbackReason.TraversalPrologueCallbackReason, kind, p_deconstruction_expression))
			switch (kind)
			{
				case deconstruction_expression.production_kind.g_deconstruction_expression_1:
					// traverse syntax tree node associated with production
					// deconstruction-expression: var deconstruction-tuple

					if (Raise_deconstruction_expression_Event (SyntaxTreeCallbackReason.TraversalMidTermCallbackReason, kind, p_deconstruction_expression))
						Traverse (p_deconstruction_expression.m_deconstruction_tuple);
					p_deconstruction_expression.turn_inc ();
					Raise_deconstruction_expression_Event (SyntaxTreeCallbackReason.TraversalMidTermCallbackReason, kind, p_deconstruction_expression);
				break;
			}
			Raise_deconstruction_expression_Event (SyntaxTreeCallbackReason.TraversalEpilogueCallbackReason, kind, p_deconstruction_expression);
			p_deconstruction_expression.unlock();
		}

		//
		// traverse syntax tree node associated with any production of syntax rule deconstruction-expression
		//

		public void TraverseCommon (deconstruction_expression p_deconstruction_expression)
		{
			deconstruction_expression.production_kind kind = (deconstruction_expression.production_kind) p_deconstruction_expression.kind;
			if (Raise_Common_Event (SyntaxTreeCallbackReason.TraversalPrologueCallbackReason, (int) kind, p_deconstruction_expression))
			switch (kind)
			{
				case deconstruction_expression.production_kind.g_deconstruction_expression_1:
					// traverse syntax tree node associated with production
					// deconstruction-expression: var deconstruction-tuple

						TraverseCommon (p_deconstruction_expression.m_var);
						TraverseCommon (p_deconstruction_expression.m_deconstruction_tuple);
				break;
			}
			Raise_Common_Event (SyntaxTreeCallbackReason.TraversalEpilogueCallbackReason, (int) kind, p_deconstruction_expression);
		}
	};
		#endregion

	public partial class SyntaxTreeBuilder : SyntaxTreeWalker
	{
		#region syntax tree builder methods associated with the syntax rule deconstruction-expression

		//
		// create syntax tree node associated with production
		// deconstruction-expression: var deconstruction-tuple

		//

		public deconstruction_expression deconstruction_expression_1 (SyntaxTreeToken p_token, deconstruction_tuple p_deconstruction_tuple)
		{
			deconstruction_expression p_deconstruction_expression_ref = new deconstruction_expression(p_token, p_deconstruction_tuple);
			p_token.parent = p_deconstruction_expression_ref;
			p_deconstruction_tuple.parent = p_deconstruction_expression_ref;
			Raise_deconstruction_expression_Event (SyntaxTreeCallbackReason.BuilderCallbackReason, deconstruction_expression.production_kind.g_deconstruction_expression_1, p_deconstruction_expression_ref);
			return p_deconstruction_expression_ref;
		}
		#endregion
	};
}
