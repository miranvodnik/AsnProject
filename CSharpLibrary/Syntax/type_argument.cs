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
	// class associated with syntax rule type-argument
	//

	[DataContract]
	public class	type_argument : SyntaxTreeBase
	{
		#region enumerated production(s) of syntax rule type-argument
		public enum production_kind : ushort	// enumerated production(s) of syntax rule type-argument
		{
			g_type_argument_1 = 1,	// type

		};
		#endregion
		#region production markers associated with the syntax rule type-argument

		// markers associated with production: type-argument -> type

		public enum production_marker_1 : ushort
		{
			m_type,
			final
		};
		#endregion
		#region Constructors and destructors associated with the syntax rule type-argument

		// Constructor declaration(s) associated with production(s) of syntax rule type-argument

		//
		// Constructor associated with the following production(s)
		// type-argument -> type

		//

		public type_argument (type p_type) : base ((uint) ProductionID._type_argument_ID, (uint) production_kind.g_type_argument_1)
		{
			++g_counter;
			_init ();
			children = (SyntaxTreeBase []) Array.CreateInstance (typeof (SyntaxTreeBase), 1);
			children[0] = m_type = p_type;
		}

		public type_argument () { }

		// Copy constructor

		public type_argument (type_argument p_type_argument) : base (p_type_argument.id, p_type_argument.kind)
		{
			++g_counter;
			_init ();
			appInfo = p_type_argument.appInfo;
			switch ((production_kind) p_type_argument.kind)
			{
				case production_kind.g_type_argument_1:
					children = (SyntaxTreeBase []) Array.CreateInstance (typeof (SyntaxTreeBase), 1);
					if ((children [0] = m_type = (p_type_argument.m_type != null) ? new type (p_type_argument.m_type) : null) != null) m_type.parent = this;
					break;
				default:
				{
					string[] args = new string[] { "type_argument" };
					throw new SyntaxTreeError (SyntaxTreeError.InvalidKindError, args);
				}
			}
		}

		// Clone node - wrapper of copy constructor

		public override SyntaxTreeBase Clone () { return (SyntaxTreeBase) new type_argument (this); }

		// Destructor

		public new void Dispose ()
		{
			base.Dispose ();
			--g_counter;

			m_type?.Dispose ();

			_init ();
		}
		#endregion
		#region Content changing and inclusion checking methods associated with the syntax rule type-argument

		// Content changing function(s) associated with production(s) of syntax rule type-argument

		//
		// Content changing function associated with following production(s)
		// type-argument -> type

		//

		public void change(type p_type)
		{
			_init ();
			this.kind = (uint) production_kind.g_type_argument_1;
			children = (SyntaxTreeBase []) Array.CreateInstance (typeof (SyntaxTreeBase), 1);
			children [0] = m_type = p_type;
			reparent (parent);
		}

		//
		// check if node 'element' is included within syntax tree associated with syntax rule type-argument
		//

		public new bool checkInclusion (SyntaxTreeBase element)
		{
			return
				(element == this) ||
				(m_type != null) && m_type.checkInclusion (element) ||
				false;
		}
		#endregion
		#region Syntax tree emit methods associated with the syntax rule type-argument

		//
		// emit production tree node associated with any production of syntax rule type-argument
		//

		public override string Emit (int depth)
		{
			string s = "";
			if (depth != 0)
			switch ((production_kind) kind)
			{
				case production_kind.g_type_argument_1:
					// emit syntax tree node associated with production
					// type-argument: type

					s += m_type.Emit (depth - 1);
				break;
			}
			return s.Trim ();
		}

		//
		// emit production tree node associated with any production of syntax rule type-argument
		//

		public override string EmitProductionTree (int depth)
		{
			string s = "type_argument (";
			if (depth != 0)
				switch ((production_kind) kind)
				{
				case production_kind.g_type_argument_1:
					// emit syntax tree node associated with production
					// type-argument: type

					s += m_type.EmitProductionTree (depth - 1);
				break;
			}
			s += ")";
			return s;
		}
		#endregion
		#region Syntax tree traversal,  reperrent, init and iterator methods associated with the syntax rule type-argument

		//
		// traverse sub-tree rooted in this node using selected syntax tree walker
		//

		public override void InvokeTraverse (SyntaxTreeWalkerCore syntaxTreeWalker) => ((SyntaxTreeWalker) syntaxTreeWalker).Traverse (this);
		public override void InvokeTraverseCommon (SyntaxTreeWalkerCore syntaxTreeWalker) => ((SyntaxTreeWalker) syntaxTreeWalker).TraverseCommon (this);

		//
		// traverse syntax tree node associated with any production of syntax rule type-argument with specified delegate
		//

		public override void Visit (Func<SyntaxTreeCallbackReason, int, SyntaxTreeBase, object, bool> visitor, object appData)
		{
			type_argument.production_kind kind = (type_argument.production_kind) this.kind;
			if (visitor (SyntaxTreeCallbackReason.TraversalPrologueCallbackReason, (int) kind, this, appData))
			switch (kind)
			{
				case type_argument.production_kind.g_type_argument_1:
					// traverse syntax tree node associated with production
					// type-argument: type

						m_type.Visit (visitor, appData);
				break;
			}
			visitor (SyntaxTreeCallbackReason.TraversalEpilogueCallbackReason, (int) kind, this, appData);
		}

		// reparent sub-tree

		public override void reparent (SyntaxTreeBase parent)
		{
			this.parent = parent;

			m_type?.reparent (this);
		}

		//
		// initialize object associated with syntax rule type-argument
		//

		public void _init ()
		{
			m_type = null;
		}
		#endregion
		#region Fields and properties associated with the syntax rule type-argument

		// counter of all nodes associated with syntax rule type-argument
		public static int g_counter;

		// objects associated with terminal and non-terminal symbols within production(s) of syntax rule type-argument
		[DataMember (Name = "m_type")] public type m_type { get; private set; }
		#endregion

	};

	public partial class SyntaxTreeWalker
	{
		#region delegates and events associated with the syntax rule type-argument

		// delegate function (callback) prototype associated with syntax rule type-argument
		public delegate bool type_argument_Callback (SyntaxTreeCallbackReason reason, type_argument.production_kind kind, type_argument p_type_argument);

		// event associated with syntax rule type-argument
		public event type_argument_Callback type_argument_Event;

		// event trigger associated with syntax rule type-argument
		public bool Raise_type_argument_Event (SyntaxTreeCallbackReason reason, type_argument.production_kind kind, type_argument p_type_argument)
		{
			bool? status = type_argument_Event?.Invoke (reason, kind, p_type_argument);
			return (status == null) || status.Value;
		}
		#endregion
		#region syntax tree traversal methods associated with the syntax rule type-argument
		//
		// traverse syntax tree node associated with any production of syntax rule type-argument
		//

		public void Traverse (type_argument p_type_argument)
		{
			if (p_type_argument.isLocked())
				return;
			p_type_argument.dolock();
			type_argument.production_kind kind = (type_argument.production_kind) p_type_argument.kind;
			p_type_argument.turn_reset ();
			if (Raise_type_argument_Event (SyntaxTreeCallbackReason.TraversalPrologueCallbackReason, kind, p_type_argument))
			switch (kind)
			{
				case type_argument.production_kind.g_type_argument_1:
					// traverse syntax tree node associated with production
					// type-argument: type

					if (Raise_type_argument_Event (SyntaxTreeCallbackReason.TraversalMidTermCallbackReason, kind, p_type_argument))
						Traverse (p_type_argument.m_type);
					p_type_argument.turn_inc ();
					Raise_type_argument_Event (SyntaxTreeCallbackReason.TraversalMidTermCallbackReason, kind, p_type_argument);
				break;
			}
			Raise_type_argument_Event (SyntaxTreeCallbackReason.TraversalEpilogueCallbackReason, kind, p_type_argument);
			p_type_argument.unlock();
		}

		//
		// traverse syntax tree node associated with any production of syntax rule type-argument
		//

		public void TraverseCommon (type_argument p_type_argument)
		{
			type_argument.production_kind kind = (type_argument.production_kind) p_type_argument.kind;
			if (Raise_Common_Event (SyntaxTreeCallbackReason.TraversalPrologueCallbackReason, (int) kind, p_type_argument))
			switch (kind)
			{
				case type_argument.production_kind.g_type_argument_1:
					// traverse syntax tree node associated with production
					// type-argument: type

						TraverseCommon (p_type_argument.m_type);
				break;
			}
			Raise_Common_Event (SyntaxTreeCallbackReason.TraversalEpilogueCallbackReason, (int) kind, p_type_argument);
		}
	};
		#endregion

	public partial class SyntaxTreeBuilder : SyntaxTreeWalker
	{
		#region syntax tree builder methods associated with the syntax rule type-argument

		//
		// create syntax tree node associated with production
		// type-argument: type

		//

		public type_argument type_argument_1 (type p_type)
		{
			type_argument p_type_argument_ref = new type_argument(p_type);
			p_type.parent = p_type_argument_ref;
			Raise_type_argument_Event (SyntaxTreeCallbackReason.BuilderCallbackReason, type_argument.production_kind.g_type_argument_1, p_type_argument_ref);
			return p_type_argument_ref;
		}
		#endregion
	};
}
