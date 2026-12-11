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
	// class associated with syntax rule default-argument
	//

	[DataContract]
	public class	default_argument : SyntaxTreeBase
	{
		#region enumerated production(s) of syntax rule default-argument
		public enum production_kind : ushort	// enumerated production(s) of syntax rule default-argument
		{
			g_default_argument_1 = 1,	// '=' expression

		};
		#endregion
		#region production markers associated with the syntax rule default-argument

		// markers associated with production: default-argument -> '=' expression

		public enum production_marker_1 : ushort
		{
			m_expression,
			final
		};
		#endregion
		#region Constructors and destructors associated with the syntax rule default-argument

		// Constructor declaration(s) associated with production(s) of syntax rule default-argument

		//
		// Constructor associated with the following production(s)
		// default-argument -> '=' expression

		//

		public default_argument (SyntaxTreeToken p_token, expression p_expression) : base ((uint) ProductionID._default_argument_ID, (uint) production_kind.g_default_argument_1)
		{
			++g_counter;
			_init ();
			children = (SyntaxTreeBase []) Array.CreateInstance (typeof (SyntaxTreeBase), 2);
			children[0] = m_equ_op = p_token;
			children[1] = m_expression = p_expression;
		}

		public default_argument () { }

		// Copy constructor

		public default_argument (default_argument p_default_argument) : base (p_default_argument.id, p_default_argument.kind)
		{
			++g_counter;
			_init ();
			appInfo = p_default_argument.appInfo;
			switch ((production_kind) p_default_argument.kind)
			{
				case production_kind.g_default_argument_1:
					children = (SyntaxTreeBase []) Array.CreateInstance (typeof (SyntaxTreeBase), 2);
					if ((children [0] = m_equ_op = (p_default_argument.m_equ_op != null) ? new SyntaxTreeToken (p_default_argument.m_equ_op) : null) != null) m_equ_op.parent = this;
					if ((children [1] = m_expression = (p_default_argument.m_expression != null) ? new expression (p_default_argument.m_expression) : null) != null) m_expression.parent = this;
					break;
				default:
				{
					string[] args = new string[] { "default_argument" };
					throw new SyntaxTreeError (SyntaxTreeError.InvalidKindError, args);
				}
			}
		}

		// Clone node - wrapper of copy constructor

		public override SyntaxTreeBase Clone () { return (SyntaxTreeBase) new default_argument (this); }

		// Destructor

		public new void Dispose ()
		{
			base.Dispose ();
			--g_counter;

			m_equ_op?.Dispose ();
			m_expression?.Dispose ();

			_init ();
		}
		#endregion
		#region Content changing and inclusion checking methods associated with the syntax rule default-argument

		// Content changing function(s) associated with production(s) of syntax rule default-argument

		//
		// Content changing function associated with following production(s)
		// default-argument -> '=' expression

		//

		public void change(SyntaxTreeToken p_token, expression p_expression)
		{
			_init ();
			this.kind = (uint) production_kind.g_default_argument_1;
			children = (SyntaxTreeBase []) Array.CreateInstance (typeof (SyntaxTreeBase), 2);
			children [0] = m_equ_op = p_token;
			children [1] = m_expression = p_expression;
			reparent (parent);
		}

		//
		// check if node 'element' is included within syntax tree associated with syntax rule default-argument
		//

		public new bool checkInclusion (SyntaxTreeBase element)
		{
			return
				(element == this) ||
				(m_equ_op != null) && m_equ_op.checkInclusion (element) ||
				(m_expression != null) && m_expression.checkInclusion (element) ||
				false;
		}
		#endregion
		#region Syntax tree emit methods associated with the syntax rule default-argument

		//
		// emit production tree node associated with any production of syntax rule default-argument
		//

		public override string Emit (int depth)
		{
			string s = "";
			if (depth != 0)
			switch ((production_kind) kind)
			{
				case production_kind.g_default_argument_1:
					// emit syntax tree node associated with production
					// default-argument: '=' expression

					s += m_equ_op.Emit (depth - 1);
					s += " ";
					s += m_expression.Emit (depth - 1);
				break;
			}
			return s.Trim ();
		}

		//
		// emit production tree node associated with any production of syntax rule default-argument
		//

		public override string EmitProductionTree (int depth)
		{
			string s = "default_argument (";
			if (depth != 0)
				switch ((production_kind) kind)
				{
				case production_kind.g_default_argument_1:
					// emit syntax tree node associated with production
					// default-argument: '=' expression

					s += "equ_op";
					s += ' ';
					s += m_expression.EmitProductionTree (depth - 1);
				break;
			}
			s += ")";
			return s;
		}
		#endregion
		#region Syntax tree traversal,  reperrent, init and iterator methods associated with the syntax rule default-argument

		//
		// traverse sub-tree rooted in this node using selected syntax tree walker
		//

		public override void InvokeTraverse (SyntaxTreeWalkerCore syntaxTreeWalker) => ((SyntaxTreeWalker) syntaxTreeWalker).Traverse (this);
		public override void InvokeTraverseCommon (SyntaxTreeWalkerCore syntaxTreeWalker) => ((SyntaxTreeWalker) syntaxTreeWalker).TraverseCommon (this);

		//
		// traverse syntax tree node associated with any production of syntax rule default-argument with specified delegate
		//

		public override void Visit (Func<SyntaxTreeCallbackReason, int, SyntaxTreeBase, object, bool> visitor, object appData)
		{
			default_argument.production_kind kind = (default_argument.production_kind) this.kind;
			if (visitor (SyntaxTreeCallbackReason.TraversalPrologueCallbackReason, (int) kind, this, appData))
			switch (kind)
			{
				case default_argument.production_kind.g_default_argument_1:
					// traverse syntax tree node associated with production
					// default-argument: '=' expression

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

			m_equ_op?.reparent (this);
			m_expression?.reparent (this);
		}

		//
		// initialize object associated with syntax rule default-argument
		//

		public void _init ()
		{
			m_equ_op = null;
			m_expression = null;
		}
		#endregion
		#region Fields and properties associated with the syntax rule default-argument

		// counter of all nodes associated with syntax rule default-argument
		public static int g_counter;

		// objects associated with terminal and non-terminal symbols within production(s) of syntax rule default-argument
		[DataMember (Name = "m_equ_op")] public SyntaxTreeToken m_equ_op { get; private set; }
		[DataMember (Name = "m_expression")] public expression m_expression { get; private set; }
		#endregion

	};

	public partial class SyntaxTreeWalker
	{
		#region delegates and events associated with the syntax rule default-argument

		// delegate function (callback) prototype associated with syntax rule default-argument
		public delegate bool default_argument_Callback (SyntaxTreeCallbackReason reason, default_argument.production_kind kind, default_argument p_default_argument);

		// event associated with syntax rule default-argument
		public event default_argument_Callback default_argument_Event;

		// event trigger associated with syntax rule default-argument
		public bool Raise_default_argument_Event (SyntaxTreeCallbackReason reason, default_argument.production_kind kind, default_argument p_default_argument)
		{
			bool? status = default_argument_Event?.Invoke (reason, kind, p_default_argument);
			return (status == null) || status.Value;
		}
		#endregion
		#region syntax tree traversal methods associated with the syntax rule default-argument
		//
		// traverse syntax tree node associated with any production of syntax rule default-argument
		//

		public void Traverse (default_argument p_default_argument)
		{
			if (p_default_argument.isLocked())
				return;
			p_default_argument.dolock();
			default_argument.production_kind kind = (default_argument.production_kind) p_default_argument.kind;
			p_default_argument.turn_reset ();
			if (Raise_default_argument_Event (SyntaxTreeCallbackReason.TraversalPrologueCallbackReason, kind, p_default_argument))
			switch (kind)
			{
				case default_argument.production_kind.g_default_argument_1:
					// traverse syntax tree node associated with production
					// default-argument: '=' expression

					if (Raise_default_argument_Event (SyntaxTreeCallbackReason.TraversalMidTermCallbackReason, kind, p_default_argument))
						Traverse (p_default_argument.m_expression);
					p_default_argument.turn_inc ();
					Raise_default_argument_Event (SyntaxTreeCallbackReason.TraversalMidTermCallbackReason, kind, p_default_argument);
				break;
			}
			Raise_default_argument_Event (SyntaxTreeCallbackReason.TraversalEpilogueCallbackReason, kind, p_default_argument);
			p_default_argument.unlock();
		}

		//
		// traverse syntax tree node associated with any production of syntax rule default-argument
		//

		public void TraverseCommon (default_argument p_default_argument)
		{
			default_argument.production_kind kind = (default_argument.production_kind) p_default_argument.kind;
			if (Raise_Common_Event (SyntaxTreeCallbackReason.TraversalPrologueCallbackReason, (int) kind, p_default_argument))
			switch (kind)
			{
				case default_argument.production_kind.g_default_argument_1:
					// traverse syntax tree node associated with production
					// default-argument: '=' expression

						TraverseCommon (p_default_argument.m_equ_op);
						TraverseCommon (p_default_argument.m_expression);
				break;
			}
			Raise_Common_Event (SyntaxTreeCallbackReason.TraversalEpilogueCallbackReason, (int) kind, p_default_argument);
		}
	};
		#endregion

	public partial class SyntaxTreeBuilder : SyntaxTreeWalker
	{
		#region syntax tree builder methods associated with the syntax rule default-argument

		//
		// create syntax tree node associated with production
		// default-argument: '=' expression

		//

		public default_argument default_argument_1 (SyntaxTreeToken p_token, expression p_expression)
		{
			default_argument p_default_argument_ref = new default_argument(p_token, p_expression);
			p_token.parent = p_default_argument_ref;
			p_expression.parent = p_default_argument_ref;
			Raise_default_argument_Event (SyntaxTreeCallbackReason.BuilderCallbackReason, default_argument.production_kind.g_default_argument_1, p_default_argument_ref);
			return p_default_argument_ref;
		}
		#endregion
	};
}
