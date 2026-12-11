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
	// class associated with syntax rule anonymous-object-creation-expression
	//

	[DataContract]
	public class	anonymous_object_creation_expression : SyntaxTreeBase
	{
		#region enumerated production(s) of syntax rule anonymous-object-creation-expression
		public enum production_kind : ushort	// enumerated production(s) of syntax rule anonymous-object-creation-expression
		{
			g_anonymous_object_creation_expression_1 = 1,	// new anonymous-object-initializer

		};
		#endregion
		#region production markers associated with the syntax rule anonymous-object-creation-expression

		// markers associated with production: anonymous-object-creation-expression -> new anonymous-object-initializer

		public enum production_marker_1 : ushort
		{
			m_anonymous_object_initializer,
			final
		};
		#endregion
		#region Constructors and destructors associated with the syntax rule anonymous-object-creation-expression

		// Constructor declaration(s) associated with production(s) of syntax rule anonymous-object-creation-expression

		//
		// Constructor associated with the following production(s)
		// anonymous-object-creation-expression -> new anonymous-object-initializer

		//

		public anonymous_object_creation_expression (SyntaxTreeToken p_token, anonymous_object_initializer p_anonymous_object_initializer) : base ((uint) ProductionID._anonymous_object_creation_expression_ID, (uint) production_kind.g_anonymous_object_creation_expression_1)
		{
			++g_counter;
			_init ();
			children = (SyntaxTreeBase []) Array.CreateInstance (typeof (SyntaxTreeBase), 2);
			children[0] = m_new = p_token;
			children[1] = m_anonymous_object_initializer = p_anonymous_object_initializer;
		}

		public anonymous_object_creation_expression () { }

		// Copy constructor

		public anonymous_object_creation_expression (anonymous_object_creation_expression p_anonymous_object_creation_expression) : base (p_anonymous_object_creation_expression.id, p_anonymous_object_creation_expression.kind)
		{
			++g_counter;
			_init ();
			appInfo = p_anonymous_object_creation_expression.appInfo;
			switch ((production_kind) p_anonymous_object_creation_expression.kind)
			{
				case production_kind.g_anonymous_object_creation_expression_1:
					children = (SyntaxTreeBase []) Array.CreateInstance (typeof (SyntaxTreeBase), 2);
					if ((children [0] = m_new = (p_anonymous_object_creation_expression.m_new != null) ? new SyntaxTreeToken (p_anonymous_object_creation_expression.m_new) : null) != null) m_new.parent = this;
					if ((children [1] = m_anonymous_object_initializer = (p_anonymous_object_creation_expression.m_anonymous_object_initializer != null) ? new anonymous_object_initializer (p_anonymous_object_creation_expression.m_anonymous_object_initializer) : null) != null) m_anonymous_object_initializer.parent = this;
					break;
				default:
				{
					string[] args = new string[] { "anonymous_object_creation_expression" };
					throw new SyntaxTreeError (SyntaxTreeError.InvalidKindError, args);
				}
			}
		}

		// Clone node - wrapper of copy constructor

		public override SyntaxTreeBase Clone () { return (SyntaxTreeBase) new anonymous_object_creation_expression (this); }

		// Destructor

		public new void Dispose ()
		{
			base.Dispose ();
			--g_counter;

			m_new?.Dispose ();
			m_anonymous_object_initializer?.Dispose ();

			_init ();
		}
		#endregion
		#region Content changing and inclusion checking methods associated with the syntax rule anonymous-object-creation-expression

		// Content changing function(s) associated with production(s) of syntax rule anonymous-object-creation-expression

		//
		// Content changing function associated with following production(s)
		// anonymous-object-creation-expression -> new anonymous-object-initializer

		//

		public void change(SyntaxTreeToken p_token, anonymous_object_initializer p_anonymous_object_initializer)
		{
			_init ();
			this.kind = (uint) production_kind.g_anonymous_object_creation_expression_1;
			children = (SyntaxTreeBase []) Array.CreateInstance (typeof (SyntaxTreeBase), 2);
			children [0] = m_new = p_token;
			children [1] = m_anonymous_object_initializer = p_anonymous_object_initializer;
			reparent (parent);
		}

		//
		// check if node 'element' is included within syntax tree associated with syntax rule anonymous-object-creation-expression
		//

		public new bool checkInclusion (SyntaxTreeBase element)
		{
			return
				(element == this) ||
				(m_new != null) && m_new.checkInclusion (element) ||
				(m_anonymous_object_initializer != null) && m_anonymous_object_initializer.checkInclusion (element) ||
				false;
		}
		#endregion
		#region Syntax tree emit methods associated with the syntax rule anonymous-object-creation-expression

		//
		// emit production tree node associated with any production of syntax rule anonymous-object-creation-expression
		//

		public override string Emit (int depth)
		{
			string s = "";
			if (depth != 0)
			switch ((production_kind) kind)
			{
				case production_kind.g_anonymous_object_creation_expression_1:
					// emit syntax tree node associated with production
					// anonymous-object-creation-expression: new anonymous-object-initializer

					s += m_new.Emit (depth - 1);
					s += " ";
					s += m_anonymous_object_initializer.Emit (depth - 1);
				break;
			}
			return s.Trim ();
		}

		//
		// emit production tree node associated with any production of syntax rule anonymous-object-creation-expression
		//

		public override string EmitProductionTree (int depth)
		{
			string s = "anonymous_object_creation_expression (";
			if (depth != 0)
				switch ((production_kind) kind)
				{
				case production_kind.g_anonymous_object_creation_expression_1:
					// emit syntax tree node associated with production
					// anonymous-object-creation-expression: new anonymous-object-initializer

					s += "new";
					s += ' ';
					s += m_anonymous_object_initializer.EmitProductionTree (depth - 1);
				break;
			}
			s += ")";
			return s;
		}
		#endregion
		#region Syntax tree traversal,  reperrent, init and iterator methods associated with the syntax rule anonymous-object-creation-expression

		//
		// traverse sub-tree rooted in this node using selected syntax tree walker
		//

		public override void InvokeTraverse (SyntaxTreeWalkerCore syntaxTreeWalker) => ((SyntaxTreeWalker) syntaxTreeWalker).Traverse (this);
		public override void InvokeTraverseCommon (SyntaxTreeWalkerCore syntaxTreeWalker) => ((SyntaxTreeWalker) syntaxTreeWalker).TraverseCommon (this);

		//
		// traverse syntax tree node associated with any production of syntax rule anonymous-object-creation-expression with specified delegate
		//

		public override void Visit (Func<SyntaxTreeCallbackReason, int, SyntaxTreeBase, object, bool> visitor, object appData)
		{
			anonymous_object_creation_expression.production_kind kind = (anonymous_object_creation_expression.production_kind) this.kind;
			if (visitor (SyntaxTreeCallbackReason.TraversalPrologueCallbackReason, (int) kind, this, appData))
			switch (kind)
			{
				case anonymous_object_creation_expression.production_kind.g_anonymous_object_creation_expression_1:
					// traverse syntax tree node associated with production
					// anonymous-object-creation-expression: new anonymous-object-initializer

						m_new.Visit (visitor, appData);
						m_anonymous_object_initializer.Visit (visitor, appData);
				break;
			}
			visitor (SyntaxTreeCallbackReason.TraversalEpilogueCallbackReason, (int) kind, this, appData);
		}

		// reparent sub-tree

		public override void reparent (SyntaxTreeBase parent)
		{
			this.parent = parent;

			m_new?.reparent (this);
			m_anonymous_object_initializer?.reparent (this);
		}

		//
		// initialize object associated with syntax rule anonymous-object-creation-expression
		//

		public void _init ()
		{
			m_new = null;
			m_anonymous_object_initializer = null;
		}
		#endregion
		#region Fields and properties associated with the syntax rule anonymous-object-creation-expression

		// counter of all nodes associated with syntax rule anonymous-object-creation-expression
		public static int g_counter;

		// objects associated with terminal and non-terminal symbols within production(s) of syntax rule anonymous-object-creation-expression
		[DataMember (Name = "m_new")] public SyntaxTreeToken m_new { get; private set; }
		[DataMember (Name = "m_anonymous_object_initializer")] public anonymous_object_initializer m_anonymous_object_initializer { get; private set; }
		#endregion

	};

	public partial class SyntaxTreeWalker
	{
		#region delegates and events associated with the syntax rule anonymous-object-creation-expression

		// delegate function (callback) prototype associated with syntax rule anonymous-object-creation-expression
		public delegate bool anonymous_object_creation_expression_Callback (SyntaxTreeCallbackReason reason, anonymous_object_creation_expression.production_kind kind, anonymous_object_creation_expression p_anonymous_object_creation_expression);

		// event associated with syntax rule anonymous-object-creation-expression
		public event anonymous_object_creation_expression_Callback anonymous_object_creation_expression_Event;

		// event trigger associated with syntax rule anonymous-object-creation-expression
		public bool Raise_anonymous_object_creation_expression_Event (SyntaxTreeCallbackReason reason, anonymous_object_creation_expression.production_kind kind, anonymous_object_creation_expression p_anonymous_object_creation_expression)
		{
			bool? status = anonymous_object_creation_expression_Event?.Invoke (reason, kind, p_anonymous_object_creation_expression);
			return (status == null) || status.Value;
		}
		#endregion
		#region syntax tree traversal methods associated with the syntax rule anonymous-object-creation-expression
		//
		// traverse syntax tree node associated with any production of syntax rule anonymous-object-creation-expression
		//

		public void Traverse (anonymous_object_creation_expression p_anonymous_object_creation_expression)
		{
			if (p_anonymous_object_creation_expression.isLocked())
				return;
			p_anonymous_object_creation_expression.dolock();
			anonymous_object_creation_expression.production_kind kind = (anonymous_object_creation_expression.production_kind) p_anonymous_object_creation_expression.kind;
			p_anonymous_object_creation_expression.turn_reset ();
			if (Raise_anonymous_object_creation_expression_Event (SyntaxTreeCallbackReason.TraversalPrologueCallbackReason, kind, p_anonymous_object_creation_expression))
			switch (kind)
			{
				case anonymous_object_creation_expression.production_kind.g_anonymous_object_creation_expression_1:
					// traverse syntax tree node associated with production
					// anonymous-object-creation-expression: new anonymous-object-initializer

					if (Raise_anonymous_object_creation_expression_Event (SyntaxTreeCallbackReason.TraversalMidTermCallbackReason, kind, p_anonymous_object_creation_expression))
						Traverse (p_anonymous_object_creation_expression.m_anonymous_object_initializer);
					p_anonymous_object_creation_expression.turn_inc ();
					Raise_anonymous_object_creation_expression_Event (SyntaxTreeCallbackReason.TraversalMidTermCallbackReason, kind, p_anonymous_object_creation_expression);
				break;
			}
			Raise_anonymous_object_creation_expression_Event (SyntaxTreeCallbackReason.TraversalEpilogueCallbackReason, kind, p_anonymous_object_creation_expression);
			p_anonymous_object_creation_expression.unlock();
		}

		//
		// traverse syntax tree node associated with any production of syntax rule anonymous-object-creation-expression
		//

		public void TraverseCommon (anonymous_object_creation_expression p_anonymous_object_creation_expression)
		{
			anonymous_object_creation_expression.production_kind kind = (anonymous_object_creation_expression.production_kind) p_anonymous_object_creation_expression.kind;
			if (Raise_Common_Event (SyntaxTreeCallbackReason.TraversalPrologueCallbackReason, (int) kind, p_anonymous_object_creation_expression))
			switch (kind)
			{
				case anonymous_object_creation_expression.production_kind.g_anonymous_object_creation_expression_1:
					// traverse syntax tree node associated with production
					// anonymous-object-creation-expression: new anonymous-object-initializer

						TraverseCommon (p_anonymous_object_creation_expression.m_new);
						TraverseCommon (p_anonymous_object_creation_expression.m_anonymous_object_initializer);
				break;
			}
			Raise_Common_Event (SyntaxTreeCallbackReason.TraversalEpilogueCallbackReason, (int) kind, p_anonymous_object_creation_expression);
		}
	};
		#endregion

	public partial class SyntaxTreeBuilder : SyntaxTreeWalker
	{
		#region syntax tree builder methods associated with the syntax rule anonymous-object-creation-expression

		//
		// create syntax tree node associated with production
		// anonymous-object-creation-expression: new anonymous-object-initializer

		//

		public anonymous_object_creation_expression anonymous_object_creation_expression_1 (SyntaxTreeToken p_token, anonymous_object_initializer p_anonymous_object_initializer)
		{
			anonymous_object_creation_expression p_anonymous_object_creation_expression_ref = new anonymous_object_creation_expression(p_token, p_anonymous_object_initializer);
			p_token.parent = p_anonymous_object_creation_expression_ref;
			p_anonymous_object_initializer.parent = p_anonymous_object_creation_expression_ref;
			Raise_anonymous_object_creation_expression_Event (SyntaxTreeCallbackReason.BuilderCallbackReason, anonymous_object_creation_expression.production_kind.g_anonymous_object_creation_expression_1, p_anonymous_object_creation_expression_ref);
			return p_anonymous_object_creation_expression_ref;
		}
		#endregion
	};
}
