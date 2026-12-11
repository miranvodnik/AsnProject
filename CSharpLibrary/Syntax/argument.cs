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
	// class associated with syntax rule argument
	//

	[DataContract]
	public class	argument : SyntaxTreeBase
	{
		#region enumerated production(s) of syntax rule argument
		public enum production_kind : ushort	// enumerated production(s) of syntax rule argument
		{
			g_argument_1 = 1,	// argument-name-optional argument-value

		};
		#endregion
		#region production markers associated with the syntax rule argument

		// markers associated with production: argument -> argument-name-optional argument-value

		public enum production_marker_1 : ushort
		{
			m_argument_name_optional,
			m_argument_value,
			final
		};
		#endregion
		#region Constructors and destructors associated with the syntax rule argument

		// Constructor declaration(s) associated with production(s) of syntax rule argument

		//
		// Constructor associated with the following production(s)
		// argument -> argument-name-optional argument-value

		//

		public argument (argument_name_optional p_argument_name_optional, argument_value p_argument_value) : base ((uint) ProductionID._argument_ID, (uint) production_kind.g_argument_1)
		{
			++g_counter;
			_init ();
			children = (SyntaxTreeBase []) Array.CreateInstance (typeof (SyntaxTreeBase), 2);
			children[0] = m_argument_name_optional = p_argument_name_optional;
			children[1] = m_argument_value = p_argument_value;
		}

		public argument () { }

		// Copy constructor

		public argument (argument p_argument) : base (p_argument.id, p_argument.kind)
		{
			++g_counter;
			_init ();
			appInfo = p_argument.appInfo;
			switch ((production_kind) p_argument.kind)
			{
				case production_kind.g_argument_1:
					children = (SyntaxTreeBase []) Array.CreateInstance (typeof (SyntaxTreeBase), 2);
					if ((children [0] = m_argument_name_optional = (p_argument.m_argument_name_optional != null) ? new argument_name_optional (p_argument.m_argument_name_optional) : null) != null) m_argument_name_optional.parent = this;
					if ((children [1] = m_argument_value = (p_argument.m_argument_value != null) ? new argument_value (p_argument.m_argument_value) : null) != null) m_argument_value.parent = this;
					break;
				default:
				{
					string[] args = new string[] { "argument" };
					throw new SyntaxTreeError (SyntaxTreeError.InvalidKindError, args);
				}
			}
		}

		// Clone node - wrapper of copy constructor

		public override SyntaxTreeBase Clone () { return (SyntaxTreeBase) new argument (this); }

		// Destructor

		public new void Dispose ()
		{
			base.Dispose ();
			--g_counter;

			m_argument_name_optional?.Dispose ();
			m_argument_value?.Dispose ();

			_init ();
		}
		#endregion
		#region Content changing and inclusion checking methods associated with the syntax rule argument

		// Content changing function(s) associated with production(s) of syntax rule argument

		//
		// Content changing function associated with following production(s)
		// argument -> argument-name-optional argument-value

		//

		public void change(argument_name_optional p_argument_name_optional, argument_value p_argument_value)
		{
			_init ();
			this.kind = (uint) production_kind.g_argument_1;
			children = (SyntaxTreeBase []) Array.CreateInstance (typeof (SyntaxTreeBase), 2);
			children [0] = m_argument_name_optional = p_argument_name_optional;
			children [1] = m_argument_value = p_argument_value;
			reparent (parent);
		}

		//
		// check if node 'element' is included within syntax tree associated with syntax rule argument
		//

		public new bool checkInclusion (SyntaxTreeBase element)
		{
			return
				(element == this) ||
				(m_argument_name_optional != null) && m_argument_name_optional.checkInclusion (element) ||
				(m_argument_value != null) && m_argument_value.checkInclusion (element) ||
				false;
		}
		#endregion
		#region Syntax tree emit methods associated with the syntax rule argument

		//
		// emit production tree node associated with any production of syntax rule argument
		//

		public override string Emit (int depth)
		{
			string s = "";
			if (depth != 0)
			switch ((production_kind) kind)
			{
				case production_kind.g_argument_1:
					// emit syntax tree node associated with production
					// argument: argument-name-optional argument-value

					s += m_argument_name_optional.Emit (depth - 1);
					s += " ";
					s += m_argument_value.Emit (depth - 1);
				break;
			}
			return s.Trim ();
		}

		//
		// emit production tree node associated with any production of syntax rule argument
		//

		public override string EmitProductionTree (int depth)
		{
			string s = "argument (";
			if (depth != 0)
				switch ((production_kind) kind)
				{
				case production_kind.g_argument_1:
					// emit syntax tree node associated with production
					// argument: argument-name-optional argument-value

					s += m_argument_name_optional.EmitProductionTree (depth - 1);
					s += ' ';
					s += m_argument_value.EmitProductionTree (depth - 1);
				break;
			}
			s += ")";
			return s;
		}
		#endregion
		#region Syntax tree traversal,  reperrent, init and iterator methods associated with the syntax rule argument

		//
		// traverse sub-tree rooted in this node using selected syntax tree walker
		//

		public override void InvokeTraverse (SyntaxTreeWalkerCore syntaxTreeWalker) => ((SyntaxTreeWalker) syntaxTreeWalker).Traverse (this);
		public override void InvokeTraverseCommon (SyntaxTreeWalkerCore syntaxTreeWalker) => ((SyntaxTreeWalker) syntaxTreeWalker).TraverseCommon (this);

		//
		// traverse syntax tree node associated with any production of syntax rule argument with specified delegate
		//

		public override void Visit (Func<SyntaxTreeCallbackReason, int, SyntaxTreeBase, object, bool> visitor, object appData)
		{
			argument.production_kind kind = (argument.production_kind) this.kind;
			if (visitor (SyntaxTreeCallbackReason.TraversalPrologueCallbackReason, (int) kind, this, appData))
			switch (kind)
			{
				case argument.production_kind.g_argument_1:
					// traverse syntax tree node associated with production
					// argument: argument-name-optional argument-value

						m_argument_name_optional.Visit (visitor, appData);
						m_argument_value.Visit (visitor, appData);
				break;
			}
			visitor (SyntaxTreeCallbackReason.TraversalEpilogueCallbackReason, (int) kind, this, appData);
		}

		// reparent sub-tree

		public override void reparent (SyntaxTreeBase parent)
		{
			this.parent = parent;

			m_argument_name_optional?.reparent (this);
			m_argument_value?.reparent (this);
		}

		//
		// initialize object associated with syntax rule argument
		//

		public void _init ()
		{
			m_argument_name_optional = null;
			m_argument_value = null;
		}
		#endregion
		#region Fields and properties associated with the syntax rule argument

		// counter of all nodes associated with syntax rule argument
		public static int g_counter;

		// objects associated with terminal and non-terminal symbols within production(s) of syntax rule argument
		[DataMember (Name = "m_argument_name_optional")] public argument_name_optional m_argument_name_optional { get; private set; }
		[DataMember (Name = "m_argument_value")] public argument_value m_argument_value { get; private set; }
		#endregion

	};

	public partial class SyntaxTreeWalker
	{
		#region delegates and events associated with the syntax rule argument

		// delegate function (callback) prototype associated with syntax rule argument
		public delegate bool argument_Callback (SyntaxTreeCallbackReason reason, argument.production_kind kind, argument p_argument);

		// event associated with syntax rule argument
		public event argument_Callback argument_Event;

		// event trigger associated with syntax rule argument
		public bool Raise_argument_Event (SyntaxTreeCallbackReason reason, argument.production_kind kind, argument p_argument)
		{
			bool? status = argument_Event?.Invoke (reason, kind, p_argument);
			return (status == null) || status.Value;
		}
		#endregion
		#region syntax tree traversal methods associated with the syntax rule argument
		//
		// traverse syntax tree node associated with any production of syntax rule argument
		//

		public void Traverse (argument p_argument)
		{
			if (p_argument.isLocked())
				return;
			p_argument.dolock();
			argument.production_kind kind = (argument.production_kind) p_argument.kind;
			p_argument.turn_reset ();
			if (Raise_argument_Event (SyntaxTreeCallbackReason.TraversalPrologueCallbackReason, kind, p_argument))
			switch (kind)
			{
				case argument.production_kind.g_argument_1:
					// traverse syntax tree node associated with production
					// argument: argument-name-optional argument-value

					if (Raise_argument_Event (SyntaxTreeCallbackReason.TraversalMidTermCallbackReason, kind, p_argument))
						Traverse (p_argument.m_argument_name_optional);
					p_argument.turn_inc ();
					if (Raise_argument_Event (SyntaxTreeCallbackReason.TraversalMidTermCallbackReason, kind, p_argument))
						Traverse (p_argument.m_argument_value);
					p_argument.turn_inc ();
					Raise_argument_Event (SyntaxTreeCallbackReason.TraversalMidTermCallbackReason, kind, p_argument);
				break;
			}
			Raise_argument_Event (SyntaxTreeCallbackReason.TraversalEpilogueCallbackReason, kind, p_argument);
			p_argument.unlock();
		}

		//
		// traverse syntax tree node associated with any production of syntax rule argument
		//

		public void TraverseCommon (argument p_argument)
		{
			argument.production_kind kind = (argument.production_kind) p_argument.kind;
			if (Raise_Common_Event (SyntaxTreeCallbackReason.TraversalPrologueCallbackReason, (int) kind, p_argument))
			switch (kind)
			{
				case argument.production_kind.g_argument_1:
					// traverse syntax tree node associated with production
					// argument: argument-name-optional argument-value

						TraverseCommon (p_argument.m_argument_name_optional);
						TraverseCommon (p_argument.m_argument_value);
				break;
			}
			Raise_Common_Event (SyntaxTreeCallbackReason.TraversalEpilogueCallbackReason, (int) kind, p_argument);
		}
	};
		#endregion

	public partial class SyntaxTreeBuilder : SyntaxTreeWalker
	{
		#region syntax tree builder methods associated with the syntax rule argument

		//
		// create syntax tree node associated with production
		// argument: argument-name-optional argument-value

		//

		public argument argument_1 (argument_name_optional p_argument_name_optional, argument_value p_argument_value)
		{
			argument p_argument_ref = new argument(p_argument_name_optional, p_argument_value);
			p_argument_name_optional.parent = p_argument_ref;
			p_argument_value.parent = p_argument_ref;
			Raise_argument_Event (SyntaxTreeCallbackReason.BuilderCallbackReason, argument.production_kind.g_argument_1, p_argument_ref);
			return p_argument_ref;
		}
		#endregion
	};
}
