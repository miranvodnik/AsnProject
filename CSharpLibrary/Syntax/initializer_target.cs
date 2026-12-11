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
	// class associated with syntax rule initializer-target
	//

	[DataContract]
	public class	initializer_target : SyntaxTreeBase
	{
		#region enumerated production(s) of syntax rule initializer-target
		public enum production_kind : ushort	// enumerated production(s) of syntax rule initializer-target
		{
			g_initializer_target_1 = 1,	// identifier

			g_initializer_target_2 = 2,	// '[' argument-list ']'

		};
		#endregion
		#region production markers associated with the syntax rule initializer-target

		// markers associated with production: initializer-target -> identifier

		public enum production_marker_1 : ushort
		{
			m_identifier,
			final
		};

		// markers associated with production: initializer-target -> '[' argument-list ']'

		public enum production_marker_2 : ushort
		{
			m_argument_list,
			final
		};
		#endregion
		#region Constructors and destructors associated with the syntax rule initializer-target

		// Constructor declaration(s) associated with production(s) of syntax rule initializer-target

		//
		// Constructor associated with the following production(s)
		// initializer-target -> identifier

		//

		public initializer_target (identifier p_identifier) : base ((uint) ProductionID._initializer_target_ID, (uint) production_kind.g_initializer_target_1)
		{
			++g_counter;
			_init ();
			children = (SyntaxTreeBase []) Array.CreateInstance (typeof (SyntaxTreeBase), 1);
			children[0] = m_identifier = p_identifier;
		}

		//
		// Constructor associated with the following production(s)
		// initializer-target -> '[' argument-list ']'

		//

		public initializer_target (SyntaxTreeToken p_token, argument_list p_argument_list, SyntaxTreeToken p_token_1) : base ((uint) ProductionID._initializer_target_ID, (uint) production_kind.g_initializer_target_2)
		{
			++g_counter;
			_init ();
			children = (SyntaxTreeBase []) Array.CreateInstance (typeof (SyntaxTreeBase), 3);
			children[0] = m_lab = p_token;
			children[1] = m_argument_list = p_argument_list;
			children[2] = m_rab = p_token_1;
		}

		public initializer_target () { }

		// Copy constructor

		public initializer_target (initializer_target p_initializer_target) : base (p_initializer_target.id, p_initializer_target.kind)
		{
			++g_counter;
			_init ();
			appInfo = p_initializer_target.appInfo;
			switch ((production_kind) p_initializer_target.kind)
			{
				case production_kind.g_initializer_target_1:
					children = (SyntaxTreeBase []) Array.CreateInstance (typeof (SyntaxTreeBase), 1);
					if ((children [0] = m_identifier = (p_initializer_target.m_identifier != null) ? new identifier (p_initializer_target.m_identifier) : null) != null) m_identifier.parent = this;
					break;
				case production_kind.g_initializer_target_2:
					children = (SyntaxTreeBase []) Array.CreateInstance (typeof (SyntaxTreeBase), 3);
					if ((children [0] = m_lab = (p_initializer_target.m_lab != null) ? new SyntaxTreeToken (p_initializer_target.m_lab) : null) != null) m_lab.parent = this;
					if ((children [1] = m_argument_list = (p_initializer_target.m_argument_list != null) ? new argument_list (p_initializer_target.m_argument_list) : null) != null) m_argument_list.parent = this;
					if ((children [2] = m_rab = (p_initializer_target.m_rab != null) ? new SyntaxTreeToken (p_initializer_target.m_rab) : null) != null) m_rab.parent = this;
					break;
				default:
				{
					string[] args = new string[] { "initializer_target" };
					throw new SyntaxTreeError (SyntaxTreeError.InvalidKindError, args);
				}
			}
		}

		// Clone node - wrapper of copy constructor

		public override SyntaxTreeBase Clone () { return (SyntaxTreeBase) new initializer_target (this); }

		// Destructor

		public new void Dispose ()
		{
			base.Dispose ();
			--g_counter;

			m_identifier?.Dispose ();
			m_lab?.Dispose ();
			m_argument_list?.Dispose ();
			m_rab?.Dispose ();

			_init ();
		}
		#endregion
		#region Content changing and inclusion checking methods associated with the syntax rule initializer-target

		// Content changing function(s) associated with production(s) of syntax rule initializer-target

		//
		// Content changing function associated with following production(s)
		// initializer-target -> identifier

		//

		public void change(identifier p_identifier)
		{
			_init ();
			this.kind = (uint) production_kind.g_initializer_target_1;
			children = (SyntaxTreeBase []) Array.CreateInstance (typeof (SyntaxTreeBase), 1);
			children [0] = m_identifier = p_identifier;
			reparent (parent);
		}

		//
		// Content changing function associated with following production(s)
		// initializer-target -> '[' argument-list ']'

		//

		public void change(SyntaxTreeToken p_token, argument_list p_argument_list, SyntaxTreeToken p_token_1)
		{
			_init ();
			this.kind = (uint) production_kind.g_initializer_target_2;
			children = (SyntaxTreeBase []) Array.CreateInstance (typeof (SyntaxTreeBase), 3);
			children [0] = m_lab = p_token;
			children [1] = m_argument_list = p_argument_list;
			children [2] = m_rab = p_token_1;
			reparent (parent);
		}

		//
		// check if node 'element' is included within syntax tree associated with syntax rule initializer-target
		//

		public new bool checkInclusion (SyntaxTreeBase element)
		{
			return
				(element == this) ||
				(m_identifier != null) && m_identifier.checkInclusion (element) ||
				(m_lab != null) && m_lab.checkInclusion (element) ||
				(m_argument_list != null) && m_argument_list.checkInclusion (element) ||
				(m_rab != null) && m_rab.checkInclusion (element) ||
				false;
		}
		#endregion
		#region Syntax tree emit methods associated with the syntax rule initializer-target

		//
		// emit production tree node associated with any production of syntax rule initializer-target
		//

		public override string Emit (int depth)
		{
			string s = "";
			if (depth != 0)
			switch ((production_kind) kind)
			{
				case production_kind.g_initializer_target_1:
					// emit syntax tree node associated with production
					// initializer-target: identifier

					s += m_identifier.Emit (depth - 1);
				break;
				case production_kind.g_initializer_target_2:
					// emit syntax tree node associated with production
					// initializer-target: '[' argument-list ']'

					s += m_lab.Emit (depth - 1);
					s += " ";
					s += m_argument_list.Emit (depth - 1);
					s += " ";
					s += m_rab.Emit (depth - 1);
				break;
			}
			return s.Trim ();
		}

		//
		// emit production tree node associated with any production of syntax rule initializer-target
		//

		public override string EmitProductionTree (int depth)
		{
			string s = "initializer_target (";
			if (depth != 0)
				switch ((production_kind) kind)
				{
				case production_kind.g_initializer_target_1:
					// emit syntax tree node associated with production
					// initializer-target: identifier

					s += m_identifier.EmitProductionTree (depth - 1);
				break;
				case production_kind.g_initializer_target_2:
					// emit syntax tree node associated with production
					// initializer-target: '[' argument-list ']'

					s += "lab";
					s += ' ';
					s += m_argument_list.EmitProductionTree (depth - 1);
					s += ' ';
					s += "rab";
				break;
			}
			s += ")";
			return s;
		}
		#endregion
		#region Syntax tree traversal,  reperrent, init and iterator methods associated with the syntax rule initializer-target

		//
		// traverse sub-tree rooted in this node using selected syntax tree walker
		//

		public override void InvokeTraverse (SyntaxTreeWalkerCore syntaxTreeWalker) => ((SyntaxTreeWalker) syntaxTreeWalker).Traverse (this);
		public override void InvokeTraverseCommon (SyntaxTreeWalkerCore syntaxTreeWalker) => ((SyntaxTreeWalker) syntaxTreeWalker).TraverseCommon (this);

		//
		// traverse syntax tree node associated with any production of syntax rule initializer-target with specified delegate
		//

		public override void Visit (Func<SyntaxTreeCallbackReason, int, SyntaxTreeBase, object, bool> visitor, object appData)
		{
			initializer_target.production_kind kind = (initializer_target.production_kind) this.kind;
			if (visitor (SyntaxTreeCallbackReason.TraversalPrologueCallbackReason, (int) kind, this, appData))
			switch (kind)
			{
				case initializer_target.production_kind.g_initializer_target_1:
					// traverse syntax tree node associated with production
					// initializer-target: identifier

						m_identifier.Visit (visitor, appData);
				break;
				case initializer_target.production_kind.g_initializer_target_2:
					// traverse syntax tree node associated with production
					// initializer-target: '[' argument-list ']'

						m_lab.Visit (visitor, appData);
						m_argument_list.Visit (visitor, appData);
						m_rab.Visit (visitor, appData);
				break;
			}
			visitor (SyntaxTreeCallbackReason.TraversalEpilogueCallbackReason, (int) kind, this, appData);
		}

		// reparent sub-tree

		public override void reparent (SyntaxTreeBase parent)
		{
			this.parent = parent;

			m_identifier?.reparent (this);
			m_lab?.reparent (this);
			m_argument_list?.reparent (this);
			m_rab?.reparent (this);
		}

		//
		// initialize object associated with syntax rule initializer-target
		//

		public void _init ()
		{
			m_identifier = null;
			m_lab = null;
			m_argument_list = null;
			m_rab = null;
		}
		#endregion
		#region Fields and properties associated with the syntax rule initializer-target

		// counter of all nodes associated with syntax rule initializer-target
		public static int g_counter;

		// objects associated with terminal and non-terminal symbols within production(s) of syntax rule initializer-target
		[DataMember (Name = "m_identifier")] public identifier m_identifier { get; private set; }
		[DataMember (Name = "m_lab")] public SyntaxTreeToken m_lab { get; private set; }
		[DataMember (Name = "m_argument_list")] public argument_list m_argument_list { get; private set; }
		[DataMember (Name = "m_rab")] public SyntaxTreeToken m_rab { get; private set; }
		#endregion

	};

	public partial class SyntaxTreeWalker
	{
		#region delegates and events associated with the syntax rule initializer-target

		// delegate function (callback) prototype associated with syntax rule initializer-target
		public delegate bool initializer_target_Callback (SyntaxTreeCallbackReason reason, initializer_target.production_kind kind, initializer_target p_initializer_target);

		// event associated with syntax rule initializer-target
		public event initializer_target_Callback initializer_target_Event;

		// event trigger associated with syntax rule initializer-target
		public bool Raise_initializer_target_Event (SyntaxTreeCallbackReason reason, initializer_target.production_kind kind, initializer_target p_initializer_target)
		{
			bool? status = initializer_target_Event?.Invoke (reason, kind, p_initializer_target);
			return (status == null) || status.Value;
		}
		#endregion
		#region syntax tree traversal methods associated with the syntax rule initializer-target
		//
		// traverse syntax tree node associated with any production of syntax rule initializer-target
		//

		public void Traverse (initializer_target p_initializer_target)
		{
			if (p_initializer_target.isLocked())
				return;
			p_initializer_target.dolock();
			initializer_target.production_kind kind = (initializer_target.production_kind) p_initializer_target.kind;
			p_initializer_target.turn_reset ();
			if (Raise_initializer_target_Event (SyntaxTreeCallbackReason.TraversalPrologueCallbackReason, kind, p_initializer_target))
			switch (kind)
			{
				case initializer_target.production_kind.g_initializer_target_1:
					// traverse syntax tree node associated with production
					// initializer-target: identifier

					if (Raise_initializer_target_Event (SyntaxTreeCallbackReason.TraversalMidTermCallbackReason, kind, p_initializer_target))
						Traverse (p_initializer_target.m_identifier);
					p_initializer_target.turn_inc ();
					Raise_initializer_target_Event (SyntaxTreeCallbackReason.TraversalMidTermCallbackReason, kind, p_initializer_target);
				break;
				case initializer_target.production_kind.g_initializer_target_2:
					// traverse syntax tree node associated with production
					// initializer-target: '[' argument-list ']'

					if (Raise_initializer_target_Event (SyntaxTreeCallbackReason.TraversalMidTermCallbackReason, kind, p_initializer_target))
						Traverse (p_initializer_target.m_argument_list);
					p_initializer_target.turn_inc ();
					Raise_initializer_target_Event (SyntaxTreeCallbackReason.TraversalMidTermCallbackReason, kind, p_initializer_target);
				break;
			}
			Raise_initializer_target_Event (SyntaxTreeCallbackReason.TraversalEpilogueCallbackReason, kind, p_initializer_target);
			p_initializer_target.unlock();
		}

		//
		// traverse syntax tree node associated with any production of syntax rule initializer-target
		//

		public void TraverseCommon (initializer_target p_initializer_target)
		{
			initializer_target.production_kind kind = (initializer_target.production_kind) p_initializer_target.kind;
			if (Raise_Common_Event (SyntaxTreeCallbackReason.TraversalPrologueCallbackReason, (int) kind, p_initializer_target))
			switch (kind)
			{
				case initializer_target.production_kind.g_initializer_target_1:
					// traverse syntax tree node associated with production
					// initializer-target: identifier

						TraverseCommon (p_initializer_target.m_identifier);
				break;
				case initializer_target.production_kind.g_initializer_target_2:
					// traverse syntax tree node associated with production
					// initializer-target: '[' argument-list ']'

						TraverseCommon (p_initializer_target.m_lab);
						TraverseCommon (p_initializer_target.m_argument_list);
						TraverseCommon (p_initializer_target.m_rab);
				break;
			}
			Raise_Common_Event (SyntaxTreeCallbackReason.TraversalEpilogueCallbackReason, (int) kind, p_initializer_target);
		}
	};
		#endregion

	public partial class SyntaxTreeBuilder : SyntaxTreeWalker
	{
		#region syntax tree builder methods associated with the syntax rule initializer-target

		//
		// create syntax tree node associated with production
		// initializer-target: identifier

		//

		public initializer_target initializer_target_1 (identifier p_identifier)
		{
			initializer_target p_initializer_target_ref = new initializer_target(p_identifier);
			p_identifier.parent = p_initializer_target_ref;
			Raise_initializer_target_Event (SyntaxTreeCallbackReason.BuilderCallbackReason, initializer_target.production_kind.g_initializer_target_1, p_initializer_target_ref);
			return p_initializer_target_ref;
		}

		//
		// create syntax tree node associated with production
		// initializer-target: '[' argument-list ']'

		//

		public initializer_target initializer_target_2 (SyntaxTreeToken p_token, argument_list p_argument_list, SyntaxTreeToken p_token_1)
		{
			initializer_target p_initializer_target_ref = new initializer_target(p_token, p_argument_list, p_token_1);
			p_token.parent = p_initializer_target_ref;
			p_argument_list.parent = p_initializer_target_ref;
			p_token_1.parent = p_initializer_target_ref;
			Raise_initializer_target_Event (SyntaxTreeCallbackReason.BuilderCallbackReason, initializer_target.production_kind.g_initializer_target_2, p_initializer_target_ref);
			return p_initializer_target_ref;
		}
		#endregion
	};
}
