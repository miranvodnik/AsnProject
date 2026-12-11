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
	// class associated with syntax rule positional-argument
	//

	[DataContract]
	public class	positional_argument : SyntaxTreeBase
	{
		#region enumerated production(s) of syntax rule positional-argument
		public enum production_kind : ushort	// enumerated production(s) of syntax rule positional-argument
		{
			g_positional_argument_1 = 1,	// argument-name-optional attribute-argument-expression

		};
		#endregion
		#region production markers associated with the syntax rule positional-argument

		// markers associated with production: positional-argument -> argument-name-optional attribute-argument-expression

		public enum production_marker_1 : ushort
		{
			m_argument_name_optional,
			m_attribute_argument_expression,
			final
		};
		#endregion
		#region Constructors and destructors associated with the syntax rule positional-argument

		// Constructor declaration(s) associated with production(s) of syntax rule positional-argument

		//
		// Constructor associated with the following production(s)
		// positional-argument -> argument-name-optional attribute-argument-expression

		//

		public positional_argument (argument_name_optional p_argument_name_optional, attribute_argument_expression p_attribute_argument_expression) : base ((uint) ProductionID._positional_argument_ID, (uint) production_kind.g_positional_argument_1)
		{
			++g_counter;
			_init ();
			children = (SyntaxTreeBase []) Array.CreateInstance (typeof (SyntaxTreeBase), 2);
			children[0] = m_argument_name_optional = p_argument_name_optional;
			children[1] = m_attribute_argument_expression = p_attribute_argument_expression;
		}

		public positional_argument () { }

		// Copy constructor

		public positional_argument (positional_argument p_positional_argument) : base (p_positional_argument.id, p_positional_argument.kind)
		{
			++g_counter;
			_init ();
			appInfo = p_positional_argument.appInfo;
			switch ((production_kind) p_positional_argument.kind)
			{
				case production_kind.g_positional_argument_1:
					children = (SyntaxTreeBase []) Array.CreateInstance (typeof (SyntaxTreeBase), 2);
					if ((children [0] = m_argument_name_optional = (p_positional_argument.m_argument_name_optional != null) ? new argument_name_optional (p_positional_argument.m_argument_name_optional) : null) != null) m_argument_name_optional.parent = this;
					if ((children [1] = m_attribute_argument_expression = (p_positional_argument.m_attribute_argument_expression != null) ? new attribute_argument_expression (p_positional_argument.m_attribute_argument_expression) : null) != null) m_attribute_argument_expression.parent = this;
					break;
				default:
				{
					string[] args = new string[] { "positional_argument" };
					throw new SyntaxTreeError (SyntaxTreeError.InvalidKindError, args);
				}
			}
		}

		// Clone node - wrapper of copy constructor

		public override SyntaxTreeBase Clone () { return (SyntaxTreeBase) new positional_argument (this); }

		// Destructor

		public new void Dispose ()
		{
			base.Dispose ();
			--g_counter;

			m_argument_name_optional?.Dispose ();
			m_attribute_argument_expression?.Dispose ();

			_init ();
		}
		#endregion
		#region Content changing and inclusion checking methods associated with the syntax rule positional-argument

		// Content changing function(s) associated with production(s) of syntax rule positional-argument

		//
		// Content changing function associated with following production(s)
		// positional-argument -> argument-name-optional attribute-argument-expression

		//

		public void change(argument_name_optional p_argument_name_optional, attribute_argument_expression p_attribute_argument_expression)
		{
			_init ();
			this.kind = (uint) production_kind.g_positional_argument_1;
			children = (SyntaxTreeBase []) Array.CreateInstance (typeof (SyntaxTreeBase), 2);
			children [0] = m_argument_name_optional = p_argument_name_optional;
			children [1] = m_attribute_argument_expression = p_attribute_argument_expression;
			reparent (parent);
		}

		//
		// check if node 'element' is included within syntax tree associated with syntax rule positional-argument
		//

		public new bool checkInclusion (SyntaxTreeBase element)
		{
			return
				(element == this) ||
				(m_argument_name_optional != null) && m_argument_name_optional.checkInclusion (element) ||
				(m_attribute_argument_expression != null) && m_attribute_argument_expression.checkInclusion (element) ||
				false;
		}
		#endregion
		#region Syntax tree emit methods associated with the syntax rule positional-argument

		//
		// emit production tree node associated with any production of syntax rule positional-argument
		//

		public override string Emit (int depth)
		{
			string s = "";
			if (depth != 0)
			switch ((production_kind) kind)
			{
				case production_kind.g_positional_argument_1:
					// emit syntax tree node associated with production
					// positional-argument: argument-name-optional attribute-argument-expression

					s += m_argument_name_optional.Emit (depth - 1);
					s += " ";
					s += m_attribute_argument_expression.Emit (depth - 1);
				break;
			}
			return s.Trim ();
		}

		//
		// emit production tree node associated with any production of syntax rule positional-argument
		//

		public override string EmitProductionTree (int depth)
		{
			string s = "positional_argument (";
			if (depth != 0)
				switch ((production_kind) kind)
				{
				case production_kind.g_positional_argument_1:
					// emit syntax tree node associated with production
					// positional-argument: argument-name-optional attribute-argument-expression

					s += m_argument_name_optional.EmitProductionTree (depth - 1);
					s += ' ';
					s += m_attribute_argument_expression.EmitProductionTree (depth - 1);
				break;
			}
			s += ")";
			return s;
		}
		#endregion
		#region Syntax tree traversal,  reperrent, init and iterator methods associated with the syntax rule positional-argument

		//
		// traverse sub-tree rooted in this node using selected syntax tree walker
		//

		public override void InvokeTraverse (SyntaxTreeWalkerCore syntaxTreeWalker) => ((SyntaxTreeWalker) syntaxTreeWalker).Traverse (this);
		public override void InvokeTraverseCommon (SyntaxTreeWalkerCore syntaxTreeWalker) => ((SyntaxTreeWalker) syntaxTreeWalker).TraverseCommon (this);

		//
		// traverse syntax tree node associated with any production of syntax rule positional-argument with specified delegate
		//

		public override void Visit (Func<SyntaxTreeCallbackReason, int, SyntaxTreeBase, object, bool> visitor, object appData)
		{
			positional_argument.production_kind kind = (positional_argument.production_kind) this.kind;
			if (visitor (SyntaxTreeCallbackReason.TraversalPrologueCallbackReason, (int) kind, this, appData))
			switch (kind)
			{
				case positional_argument.production_kind.g_positional_argument_1:
					// traverse syntax tree node associated with production
					// positional-argument: argument-name-optional attribute-argument-expression

						m_argument_name_optional.Visit (visitor, appData);
						m_attribute_argument_expression.Visit (visitor, appData);
				break;
			}
			visitor (SyntaxTreeCallbackReason.TraversalEpilogueCallbackReason, (int) kind, this, appData);
		}

		// reparent sub-tree

		public override void reparent (SyntaxTreeBase parent)
		{
			this.parent = parent;

			m_argument_name_optional?.reparent (this);
			m_attribute_argument_expression?.reparent (this);
		}

		//
		// initialize object associated with syntax rule positional-argument
		//

		public void _init ()
		{
			m_argument_name_optional = null;
			m_attribute_argument_expression = null;
		}
		#endregion
		#region Fields and properties associated with the syntax rule positional-argument

		// counter of all nodes associated with syntax rule positional-argument
		public static int g_counter;

		// objects associated with terminal and non-terminal symbols within production(s) of syntax rule positional-argument
		[DataMember (Name = "m_argument_name_optional")] public argument_name_optional m_argument_name_optional { get; private set; }
		[DataMember (Name = "m_attribute_argument_expression")] public attribute_argument_expression m_attribute_argument_expression { get; private set; }
		#endregion

	};

	public partial class SyntaxTreeWalker
	{
		#region delegates and events associated with the syntax rule positional-argument

		// delegate function (callback) prototype associated with syntax rule positional-argument
		public delegate bool positional_argument_Callback (SyntaxTreeCallbackReason reason, positional_argument.production_kind kind, positional_argument p_positional_argument);

		// event associated with syntax rule positional-argument
		public event positional_argument_Callback positional_argument_Event;

		// event trigger associated with syntax rule positional-argument
		public bool Raise_positional_argument_Event (SyntaxTreeCallbackReason reason, positional_argument.production_kind kind, positional_argument p_positional_argument)
		{
			bool? status = positional_argument_Event?.Invoke (reason, kind, p_positional_argument);
			return (status == null) || status.Value;
		}
		#endregion
		#region syntax tree traversal methods associated with the syntax rule positional-argument
		//
		// traverse syntax tree node associated with any production of syntax rule positional-argument
		//

		public void Traverse (positional_argument p_positional_argument)
		{
			if (p_positional_argument.isLocked())
				return;
			p_positional_argument.dolock();
			positional_argument.production_kind kind = (positional_argument.production_kind) p_positional_argument.kind;
			p_positional_argument.turn_reset ();
			if (Raise_positional_argument_Event (SyntaxTreeCallbackReason.TraversalPrologueCallbackReason, kind, p_positional_argument))
			switch (kind)
			{
				case positional_argument.production_kind.g_positional_argument_1:
					// traverse syntax tree node associated with production
					// positional-argument: argument-name-optional attribute-argument-expression

					if (Raise_positional_argument_Event (SyntaxTreeCallbackReason.TraversalMidTermCallbackReason, kind, p_positional_argument))
						Traverse (p_positional_argument.m_argument_name_optional);
					p_positional_argument.turn_inc ();
					if (Raise_positional_argument_Event (SyntaxTreeCallbackReason.TraversalMidTermCallbackReason, kind, p_positional_argument))
						Traverse (p_positional_argument.m_attribute_argument_expression);
					p_positional_argument.turn_inc ();
					Raise_positional_argument_Event (SyntaxTreeCallbackReason.TraversalMidTermCallbackReason, kind, p_positional_argument);
				break;
			}
			Raise_positional_argument_Event (SyntaxTreeCallbackReason.TraversalEpilogueCallbackReason, kind, p_positional_argument);
			p_positional_argument.unlock();
		}

		//
		// traverse syntax tree node associated with any production of syntax rule positional-argument
		//

		public void TraverseCommon (positional_argument p_positional_argument)
		{
			positional_argument.production_kind kind = (positional_argument.production_kind) p_positional_argument.kind;
			if (Raise_Common_Event (SyntaxTreeCallbackReason.TraversalPrologueCallbackReason, (int) kind, p_positional_argument))
			switch (kind)
			{
				case positional_argument.production_kind.g_positional_argument_1:
					// traverse syntax tree node associated with production
					// positional-argument: argument-name-optional attribute-argument-expression

						TraverseCommon (p_positional_argument.m_argument_name_optional);
						TraverseCommon (p_positional_argument.m_attribute_argument_expression);
				break;
			}
			Raise_Common_Event (SyntaxTreeCallbackReason.TraversalEpilogueCallbackReason, (int) kind, p_positional_argument);
		}
	};
		#endregion

	public partial class SyntaxTreeBuilder : SyntaxTreeWalker
	{
		#region syntax tree builder methods associated with the syntax rule positional-argument

		//
		// create syntax tree node associated with production
		// positional-argument: argument-name-optional attribute-argument-expression

		//

		public positional_argument positional_argument_1 (argument_name_optional p_argument_name_optional, attribute_argument_expression p_attribute_argument_expression)
		{
			positional_argument p_positional_argument_ref = new positional_argument(p_argument_name_optional, p_attribute_argument_expression);
			p_argument_name_optional.parent = p_positional_argument_ref;
			p_attribute_argument_expression.parent = p_positional_argument_ref;
			Raise_positional_argument_Event (SyntaxTreeCallbackReason.BuilderCallbackReason, positional_argument.production_kind.g_positional_argument_1, p_positional_argument_ref);
			return p_positional_argument_ref;
		}
		#endregion
	};
}
