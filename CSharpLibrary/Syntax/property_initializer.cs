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
	// class associated with syntax rule property-initializer
	//

	[DataContract]
	public class	property_initializer : SyntaxTreeBase
	{
		#region enumerated production(s) of syntax rule property-initializer
		public enum production_kind : ushort	// enumerated production(s) of syntax rule property-initializer
		{
			g_property_initializer_1 = 1,	// '=' variable-initializer ';'

		};
		#endregion
		#region production markers associated with the syntax rule property-initializer

		// markers associated with production: property-initializer -> '=' variable-initializer ';'

		public enum production_marker_1 : ushort
		{
			m_variable_initializer,
			final
		};
		#endregion
		#region Constructors and destructors associated with the syntax rule property-initializer

		// Constructor declaration(s) associated with production(s) of syntax rule property-initializer

		//
		// Constructor associated with the following production(s)
		// property-initializer -> '=' variable-initializer ';'

		//

		public property_initializer (SyntaxTreeToken p_token, variable_initializer p_variable_initializer, SyntaxTreeToken p_token_1) : base ((uint) ProductionID._property_initializer_ID, (uint) production_kind.g_property_initializer_1)
		{
			++g_counter;
			_init ();
			children = (SyntaxTreeBase []) Array.CreateInstance (typeof (SyntaxTreeBase), 3);
			children[0] = m_equ_op = p_token;
			children[1] = m_variable_initializer = p_variable_initializer;
			children[2] = m_semicolon = p_token_1;
		}

		public property_initializer () { }

		// Copy constructor

		public property_initializer (property_initializer p_property_initializer) : base (p_property_initializer.id, p_property_initializer.kind)
		{
			++g_counter;
			_init ();
			appInfo = p_property_initializer.appInfo;
			switch ((production_kind) p_property_initializer.kind)
			{
				case production_kind.g_property_initializer_1:
					children = (SyntaxTreeBase []) Array.CreateInstance (typeof (SyntaxTreeBase), 3);
					if ((children [0] = m_equ_op = (p_property_initializer.m_equ_op != null) ? new SyntaxTreeToken (p_property_initializer.m_equ_op) : null) != null) m_equ_op.parent = this;
					if ((children [1] = m_variable_initializer = (p_property_initializer.m_variable_initializer != null) ? new variable_initializer (p_property_initializer.m_variable_initializer) : null) != null) m_variable_initializer.parent = this;
					if ((children [2] = m_semicolon = (p_property_initializer.m_semicolon != null) ? new SyntaxTreeToken (p_property_initializer.m_semicolon) : null) != null) m_semicolon.parent = this;
					break;
				default:
				{
					string[] args = new string[] { "property_initializer" };
					throw new SyntaxTreeError (SyntaxTreeError.InvalidKindError, args);
				}
			}
		}

		// Clone node - wrapper of copy constructor

		public override SyntaxTreeBase Clone () { return (SyntaxTreeBase) new property_initializer (this); }

		// Destructor

		public new void Dispose ()
		{
			base.Dispose ();
			--g_counter;

			m_equ_op?.Dispose ();
			m_variable_initializer?.Dispose ();
			m_semicolon?.Dispose ();

			_init ();
		}
		#endregion
		#region Content changing and inclusion checking methods associated with the syntax rule property-initializer

		// Content changing function(s) associated with production(s) of syntax rule property-initializer

		//
		// Content changing function associated with following production(s)
		// property-initializer -> '=' variable-initializer ';'

		//

		public void change(SyntaxTreeToken p_token, variable_initializer p_variable_initializer, SyntaxTreeToken p_token_1)
		{
			_init ();
			this.kind = (uint) production_kind.g_property_initializer_1;
			children = (SyntaxTreeBase []) Array.CreateInstance (typeof (SyntaxTreeBase), 3);
			children [0] = m_equ_op = p_token;
			children [1] = m_variable_initializer = p_variable_initializer;
			children [2] = m_semicolon = p_token_1;
			reparent (parent);
		}

		//
		// check if node 'element' is included within syntax tree associated with syntax rule property-initializer
		//

		public new bool checkInclusion (SyntaxTreeBase element)
		{
			return
				(element == this) ||
				(m_equ_op != null) && m_equ_op.checkInclusion (element) ||
				(m_variable_initializer != null) && m_variable_initializer.checkInclusion (element) ||
				(m_semicolon != null) && m_semicolon.checkInclusion (element) ||
				false;
		}
		#endregion
		#region Syntax tree emit methods associated with the syntax rule property-initializer

		//
		// emit production tree node associated with any production of syntax rule property-initializer
		//

		public override string Emit (int depth)
		{
			string s = "";
			if (depth != 0)
			switch ((production_kind) kind)
			{
				case production_kind.g_property_initializer_1:
					// emit syntax tree node associated with production
					// property-initializer: '=' variable-initializer ';'

					s += m_equ_op.Emit (depth - 1);
					s += " ";
					s += m_variable_initializer.Emit (depth - 1);
					s += " ";
					s += m_semicolon.Emit (depth - 1);
				break;
			}
			return s.Trim ();
		}

		//
		// emit production tree node associated with any production of syntax rule property-initializer
		//

		public override string EmitProductionTree (int depth)
		{
			string s = "property_initializer (";
			if (depth != 0)
				switch ((production_kind) kind)
				{
				case production_kind.g_property_initializer_1:
					// emit syntax tree node associated with production
					// property-initializer: '=' variable-initializer ';'

					s += "equ_op";
					s += ' ';
					s += m_variable_initializer.EmitProductionTree (depth - 1);
					s += ' ';
					s += "semicolon";
				break;
			}
			s += ")";
			return s;
		}
		#endregion
		#region Syntax tree traversal,  reperrent, init and iterator methods associated with the syntax rule property-initializer

		//
		// traverse sub-tree rooted in this node using selected syntax tree walker
		//

		public override void InvokeTraverse (SyntaxTreeWalkerCore syntaxTreeWalker) => ((SyntaxTreeWalker) syntaxTreeWalker).Traverse (this);
		public override void InvokeTraverseCommon (SyntaxTreeWalkerCore syntaxTreeWalker) => ((SyntaxTreeWalker) syntaxTreeWalker).TraverseCommon (this);

		//
		// traverse syntax tree node associated with any production of syntax rule property-initializer with specified delegate
		//

		public override void Visit (Func<SyntaxTreeCallbackReason, int, SyntaxTreeBase, object, bool> visitor, object appData)
		{
			property_initializer.production_kind kind = (property_initializer.production_kind) this.kind;
			if (visitor (SyntaxTreeCallbackReason.TraversalPrologueCallbackReason, (int) kind, this, appData))
			switch (kind)
			{
				case property_initializer.production_kind.g_property_initializer_1:
					// traverse syntax tree node associated with production
					// property-initializer: '=' variable-initializer ';'

						m_equ_op.Visit (visitor, appData);
						m_variable_initializer.Visit (visitor, appData);
						m_semicolon.Visit (visitor, appData);
				break;
			}
			visitor (SyntaxTreeCallbackReason.TraversalEpilogueCallbackReason, (int) kind, this, appData);
		}

		// reparent sub-tree

		public override void reparent (SyntaxTreeBase parent)
		{
			this.parent = parent;

			m_equ_op?.reparent (this);
			m_variable_initializer?.reparent (this);
			m_semicolon?.reparent (this);
		}

		//
		// initialize object associated with syntax rule property-initializer
		//

		public void _init ()
		{
			m_equ_op = null;
			m_variable_initializer = null;
			m_semicolon = null;
		}
		#endregion
		#region Fields and properties associated with the syntax rule property-initializer

		// counter of all nodes associated with syntax rule property-initializer
		public static int g_counter;

		// objects associated with terminal and non-terminal symbols within production(s) of syntax rule property-initializer
		[DataMember (Name = "m_equ_op")] public SyntaxTreeToken m_equ_op { get; private set; }
		[DataMember (Name = "m_variable_initializer")] public variable_initializer m_variable_initializer { get; private set; }
		[DataMember (Name = "m_semicolon")] public SyntaxTreeToken m_semicolon { get; private set; }
		#endregion

	};

	public partial class SyntaxTreeWalker
	{
		#region delegates and events associated with the syntax rule property-initializer

		// delegate function (callback) prototype associated with syntax rule property-initializer
		public delegate bool property_initializer_Callback (SyntaxTreeCallbackReason reason, property_initializer.production_kind kind, property_initializer p_property_initializer);

		// event associated with syntax rule property-initializer
		public event property_initializer_Callback property_initializer_Event;

		// event trigger associated with syntax rule property-initializer
		public bool Raise_property_initializer_Event (SyntaxTreeCallbackReason reason, property_initializer.production_kind kind, property_initializer p_property_initializer)
		{
			bool? status = property_initializer_Event?.Invoke (reason, kind, p_property_initializer);
			return (status == null) || status.Value;
		}
		#endregion
		#region syntax tree traversal methods associated with the syntax rule property-initializer
		//
		// traverse syntax tree node associated with any production of syntax rule property-initializer
		//

		public void Traverse (property_initializer p_property_initializer)
		{
			if (p_property_initializer.isLocked())
				return;
			p_property_initializer.dolock();
			property_initializer.production_kind kind = (property_initializer.production_kind) p_property_initializer.kind;
			p_property_initializer.turn_reset ();
			if (Raise_property_initializer_Event (SyntaxTreeCallbackReason.TraversalPrologueCallbackReason, kind, p_property_initializer))
			switch (kind)
			{
				case property_initializer.production_kind.g_property_initializer_1:
					// traverse syntax tree node associated with production
					// property-initializer: '=' variable-initializer ';'

					if (Raise_property_initializer_Event (SyntaxTreeCallbackReason.TraversalMidTermCallbackReason, kind, p_property_initializer))
						Traverse (p_property_initializer.m_variable_initializer);
					p_property_initializer.turn_inc ();
					Raise_property_initializer_Event (SyntaxTreeCallbackReason.TraversalMidTermCallbackReason, kind, p_property_initializer);
				break;
			}
			Raise_property_initializer_Event (SyntaxTreeCallbackReason.TraversalEpilogueCallbackReason, kind, p_property_initializer);
			p_property_initializer.unlock();
		}

		//
		// traverse syntax tree node associated with any production of syntax rule property-initializer
		//

		public void TraverseCommon (property_initializer p_property_initializer)
		{
			property_initializer.production_kind kind = (property_initializer.production_kind) p_property_initializer.kind;
			if (Raise_Common_Event (SyntaxTreeCallbackReason.TraversalPrologueCallbackReason, (int) kind, p_property_initializer))
			switch (kind)
			{
				case property_initializer.production_kind.g_property_initializer_1:
					// traverse syntax tree node associated with production
					// property-initializer: '=' variable-initializer ';'

						TraverseCommon (p_property_initializer.m_equ_op);
						TraverseCommon (p_property_initializer.m_variable_initializer);
						TraverseCommon (p_property_initializer.m_semicolon);
				break;
			}
			Raise_Common_Event (SyntaxTreeCallbackReason.TraversalEpilogueCallbackReason, (int) kind, p_property_initializer);
		}
	};
		#endregion

	public partial class SyntaxTreeBuilder : SyntaxTreeWalker
	{
		#region syntax tree builder methods associated with the syntax rule property-initializer

		//
		// create syntax tree node associated with production
		// property-initializer: '=' variable-initializer ';'

		//

		public property_initializer property_initializer_1 (SyntaxTreeToken p_token, variable_initializer p_variable_initializer, SyntaxTreeToken p_token_1)
		{
			property_initializer p_property_initializer_ref = new property_initializer(p_token, p_variable_initializer, p_token_1);
			p_token.parent = p_property_initializer_ref;
			p_variable_initializer.parent = p_property_initializer_ref;
			p_token_1.parent = p_property_initializer_ref;
			Raise_property_initializer_Event (SyntaxTreeCallbackReason.BuilderCallbackReason, property_initializer.production_kind.g_property_initializer_1, p_property_initializer_ref);
			return p_property_initializer_ref;
		}
		#endregion
	};
}
