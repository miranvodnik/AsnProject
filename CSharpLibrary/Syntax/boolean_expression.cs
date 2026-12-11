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
	// class associated with syntax rule boolean-expression
	//

	[DataContract]
	public class	boolean_expression : SyntaxTreeBase
	{
		#region enumerated production(s) of syntax rule boolean-expression
		public enum production_kind : ushort	// enumerated production(s) of syntax rule boolean-expression
		{
			g_boolean_expression_1 = 1,	// expression

		};
		#endregion
		#region production markers associated with the syntax rule boolean-expression

		// markers associated with production: boolean-expression -> expression

		public enum production_marker_1 : ushort
		{
			m_expression,
			final
		};
		#endregion
		#region Constructors and destructors associated with the syntax rule boolean-expression

		// Constructor declaration(s) associated with production(s) of syntax rule boolean-expression

		//
		// Constructor associated with the following production(s)
		// boolean-expression -> expression

		//

		public boolean_expression (expression p_expression) : base ((uint) ProductionID._boolean_expression_ID, (uint) production_kind.g_boolean_expression_1)
		{
			++g_counter;
			_init ();
			children = (SyntaxTreeBase []) Array.CreateInstance (typeof (SyntaxTreeBase), 1);
			children[0] = m_expression = p_expression;
		}

		public boolean_expression () { }

		// Copy constructor

		public boolean_expression (boolean_expression p_boolean_expression) : base (p_boolean_expression.id, p_boolean_expression.kind)
		{
			++g_counter;
			_init ();
			appInfo = p_boolean_expression.appInfo;
			switch ((production_kind) p_boolean_expression.kind)
			{
				case production_kind.g_boolean_expression_1:
					children = (SyntaxTreeBase []) Array.CreateInstance (typeof (SyntaxTreeBase), 1);
					if ((children [0] = m_expression = (p_boolean_expression.m_expression != null) ? new expression (p_boolean_expression.m_expression) : null) != null) m_expression.parent = this;
					break;
				default:
				{
					string[] args = new string[] { "boolean_expression" };
					throw new SyntaxTreeError (SyntaxTreeError.InvalidKindError, args);
				}
			}
		}

		// Clone node - wrapper of copy constructor

		public override SyntaxTreeBase Clone () { return (SyntaxTreeBase) new boolean_expression (this); }

		// Destructor

		public new void Dispose ()
		{
			base.Dispose ();
			--g_counter;

			m_expression?.Dispose ();

			_init ();
		}
		#endregion
		#region Content changing and inclusion checking methods associated with the syntax rule boolean-expression

		// Content changing function(s) associated with production(s) of syntax rule boolean-expression

		//
		// Content changing function associated with following production(s)
		// boolean-expression -> expression

		//

		public void change(expression p_expression)
		{
			_init ();
			this.kind = (uint) production_kind.g_boolean_expression_1;
			children = (SyntaxTreeBase []) Array.CreateInstance (typeof (SyntaxTreeBase), 1);
			children [0] = m_expression = p_expression;
			reparent (parent);
		}

		//
		// check if node 'element' is included within syntax tree associated with syntax rule boolean-expression
		//

		public new bool checkInclusion (SyntaxTreeBase element)
		{
			return
				(element == this) ||
				(m_expression != null) && m_expression.checkInclusion (element) ||
				false;
		}
		#endregion
		#region Syntax tree emit methods associated with the syntax rule boolean-expression

		//
		// emit production tree node associated with any production of syntax rule boolean-expression
		//

		public override string Emit (int depth)
		{
			string s = "";
			if (depth != 0)
			switch ((production_kind) kind)
			{
				case production_kind.g_boolean_expression_1:
					// emit syntax tree node associated with production
					// boolean-expression: expression

					s += m_expression.Emit (depth - 1);
				break;
			}
			return s.Trim ();
		}

		//
		// emit production tree node associated with any production of syntax rule boolean-expression
		//

		public override string EmitProductionTree (int depth)
		{
			string s = "boolean_expression (";
			if (depth != 0)
				switch ((production_kind) kind)
				{
				case production_kind.g_boolean_expression_1:
					// emit syntax tree node associated with production
					// boolean-expression: expression

					s += m_expression.EmitProductionTree (depth - 1);
				break;
			}
			s += ")";
			return s;
		}
		#endregion
		#region Syntax tree traversal,  reperrent, init and iterator methods associated with the syntax rule boolean-expression

		//
		// traverse sub-tree rooted in this node using selected syntax tree walker
		//

		public override void InvokeTraverse (SyntaxTreeWalkerCore syntaxTreeWalker) => ((SyntaxTreeWalker) syntaxTreeWalker).Traverse (this);
		public override void InvokeTraverseCommon (SyntaxTreeWalkerCore syntaxTreeWalker) => ((SyntaxTreeWalker) syntaxTreeWalker).TraverseCommon (this);

		//
		// traverse syntax tree node associated with any production of syntax rule boolean-expression with specified delegate
		//

		public override void Visit (Func<SyntaxTreeCallbackReason, int, SyntaxTreeBase, object, bool> visitor, object appData)
		{
			boolean_expression.production_kind kind = (boolean_expression.production_kind) this.kind;
			if (visitor (SyntaxTreeCallbackReason.TraversalPrologueCallbackReason, (int) kind, this, appData))
			switch (kind)
			{
				case boolean_expression.production_kind.g_boolean_expression_1:
					// traverse syntax tree node associated with production
					// boolean-expression: expression

						m_expression.Visit (visitor, appData);
				break;
			}
			visitor (SyntaxTreeCallbackReason.TraversalEpilogueCallbackReason, (int) kind, this, appData);
		}

		// reparent sub-tree

		public override void reparent (SyntaxTreeBase parent)
		{
			this.parent = parent;

			m_expression?.reparent (this);
		}

		//
		// initialize object associated with syntax rule boolean-expression
		//

		public void _init ()
		{
			m_expression = null;
		}
		#endregion
		#region Fields and properties associated with the syntax rule boolean-expression

		// counter of all nodes associated with syntax rule boolean-expression
		public static int g_counter;

		// objects associated with terminal and non-terminal symbols within production(s) of syntax rule boolean-expression
		[DataMember (Name = "m_expression")] public expression m_expression { get; private set; }
		#endregion

	};

	public partial class SyntaxTreeWalker
	{
		#region delegates and events associated with the syntax rule boolean-expression

		// delegate function (callback) prototype associated with syntax rule boolean-expression
		public delegate bool boolean_expression_Callback (SyntaxTreeCallbackReason reason, boolean_expression.production_kind kind, boolean_expression p_boolean_expression);

		// event associated with syntax rule boolean-expression
		public event boolean_expression_Callback boolean_expression_Event;

		// event trigger associated with syntax rule boolean-expression
		public bool Raise_boolean_expression_Event (SyntaxTreeCallbackReason reason, boolean_expression.production_kind kind, boolean_expression p_boolean_expression)
		{
			bool? status = boolean_expression_Event?.Invoke (reason, kind, p_boolean_expression);
			return (status == null) || status.Value;
		}
		#endregion
		#region syntax tree traversal methods associated with the syntax rule boolean-expression
		//
		// traverse syntax tree node associated with any production of syntax rule boolean-expression
		//

		public void Traverse (boolean_expression p_boolean_expression)
		{
			if (p_boolean_expression.isLocked())
				return;
			p_boolean_expression.dolock();
			boolean_expression.production_kind kind = (boolean_expression.production_kind) p_boolean_expression.kind;
			p_boolean_expression.turn_reset ();
			if (Raise_boolean_expression_Event (SyntaxTreeCallbackReason.TraversalPrologueCallbackReason, kind, p_boolean_expression))
			switch (kind)
			{
				case boolean_expression.production_kind.g_boolean_expression_1:
					// traverse syntax tree node associated with production
					// boolean-expression: expression

					if (Raise_boolean_expression_Event (SyntaxTreeCallbackReason.TraversalMidTermCallbackReason, kind, p_boolean_expression))
						Traverse (p_boolean_expression.m_expression);
					p_boolean_expression.turn_inc ();
					Raise_boolean_expression_Event (SyntaxTreeCallbackReason.TraversalMidTermCallbackReason, kind, p_boolean_expression);
				break;
			}
			Raise_boolean_expression_Event (SyntaxTreeCallbackReason.TraversalEpilogueCallbackReason, kind, p_boolean_expression);
			p_boolean_expression.unlock();
		}

		//
		// traverse syntax tree node associated with any production of syntax rule boolean-expression
		//

		public void TraverseCommon (boolean_expression p_boolean_expression)
		{
			boolean_expression.production_kind kind = (boolean_expression.production_kind) p_boolean_expression.kind;
			if (Raise_Common_Event (SyntaxTreeCallbackReason.TraversalPrologueCallbackReason, (int) kind, p_boolean_expression))
			switch (kind)
			{
				case boolean_expression.production_kind.g_boolean_expression_1:
					// traverse syntax tree node associated with production
					// boolean-expression: expression

						TraverseCommon (p_boolean_expression.m_expression);
				break;
			}
			Raise_Common_Event (SyntaxTreeCallbackReason.TraversalEpilogueCallbackReason, (int) kind, p_boolean_expression);
		}
	};
		#endregion

	public partial class SyntaxTreeBuilder : SyntaxTreeWalker
	{
		#region syntax tree builder methods associated with the syntax rule boolean-expression

		//
		// create syntax tree node associated with production
		// boolean-expression: expression

		//

		public boolean_expression boolean_expression_1 (expression p_expression)
		{
			boolean_expression p_boolean_expression_ref = new boolean_expression(p_expression);
			p_expression.parent = p_boolean_expression_ref;
			Raise_boolean_expression_Event (SyntaxTreeCallbackReason.BuilderCallbackReason, boolean_expression.production_kind.g_boolean_expression_1, p_boolean_expression_ref);
			return p_boolean_expression_ref;
		}
		#endregion
	};
}
